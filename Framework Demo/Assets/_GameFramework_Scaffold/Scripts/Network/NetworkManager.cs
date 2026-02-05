using UnityEngine;
using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using XLua;
using Google.Protobuf;

namespace GameFramework
{
    [LuaCallCSharp]
    public class NetworkManager : MonoBehaviour
    {
        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;
        private Uri _serverUri;
        
        // Queue for dispatching messages to main thread
        private Queue<byte[]> _msgQueue = new Queue<byte[]>();
        // Queue for dispatching events to main thread
        private Queue<Action> _eventQueue = new Queue<Action>();
        private object _queueLock = new object();

        // Lua callbacks
        public Action OnConnect;
        public Action OnClose;
        public Action<byte[]> OnMessage; // Raw bytes (Legacy)
        public Action<int, object> OnMessageObj; // Protobuf Object (ID, Object)
        public Action<string> OnError;

        private INetworkProtocolHelper _protocolHelper;

        public void SetProtocolHelper(INetworkProtocolHelper helper)
        {
            _protocolHelper = helper;
            _protocolHelper?.Initialize();
            Debug.Log($"[Network] Protocol Helper set to {_protocolHelper?.GetType().Name}");
        }

        public bool IsConnected => _ws != null && _ws.State == WebSocketState.Open;

        public void Connect(string url)
        {
            if (IsConnected) return;
            _serverUri = new Uri(url);
            ConnectAsync();
        }

        private async void ConnectAsync()
        {
            try
            {
                _ws = new ClientWebSocket();
                _cts = new CancellationTokenSource();
                Debug.Log($"[Network] Connecting to {_serverUri}...");
                
                await _ws.ConnectAsync(_serverUri, _cts.Token);
                Debug.Log("[Network] Connected!");
                
                // Enqueue OnConnect event to main thread
                lock (_queueLock)
                {
                    _eventQueue.Enqueue(() => OnConnect?.Invoke());
                }

                ReceiveLoop();
            }
            catch (Exception e)
            {
                if (_cts != null && !_cts.IsCancellationRequested)
                {
                    // Filter out WebSocketException if it\u0027s just a connection error
                    if (e is WebSocketException || e.Message.Contains("unsupported header"))
                    {
                        Debug.LogWarning($"[Network] Connection Failed: {e.Message}");
                    }
                    else
                    {
                        Debug.LogError($"[Network] Connect Error: {e.Message}");
                    }

                    lock (_queueLock)
                    {
                        _eventQueue.Enqueue(() => OnError?.Invoke(e.Message));
                    }
                }
                Close();
            }
        }

        // Send Object (called from Lua)
        public async void Send(int protoId, object msgObj)
        {
            if (!IsConnected) return;
            if (msgObj == null) return;
            if (_protocolHelper == null)
            {
                Debug.LogError("[Network] Protocol Helper not set!");
                return;
            }

            try
            {
                // Serialize
                byte[] body = _protocolHelper.Serialize(msgObj);
                if (body == null) return;

                // Build Packet: [ProtoID(4) + Body]
                byte[] idBytes = BitConverter.GetBytes(protoId);
                if (BitConverter.IsLittleEndian) Array.Reverse(idBytes); // Big Endian

                byte[] packet = new byte[4 + body.Length];
                Array.Copy(idBytes, 0, packet, 0, 4);
                Array.Copy(body, 0, packet, 4, body.Length);

                await _ws.SendAsync(new ArraySegment<byte>(packet), WebSocketMessageType.Binary, true, _cts.Token);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Network] Send Error: {e.Message}");
                lock (_queueLock)
                {
                    _eventQueue.Enqueue(() => OnError?.Invoke(e.Message));
                }
            }
        }

        private async void ReceiveLoop()
        {
            var buffer = new byte[8192];
            try
            {
                while (_ws != null && _ws.State == WebSocketState.Open && !_cts.IsCancellationRequested)
                {
                    var result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token);
                    
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Server closed", _cts.Token);
                        break;
                    }

                    if (result.Count > 0)
                    {
                        byte[] data = new byte[result.Count];
                        Array.Copy(buffer, data, result.Count);
                        
                        lock (_queueLock)
                        {
                            _msgQueue.Enqueue(data);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                if (_cts != null && !_cts.IsCancellationRequested)
                {
                    Debug.LogError($"[Network] Receive Error: {e.Message}");
                    lock (_queueLock)
                    {
                        _eventQueue.Enqueue(() => OnError?.Invoke(e.Message));
                    }
                }
            }
            finally
            {
                Close();
            }
        }

        public void Close()
        {
            if (_ws != null)
            {
                try 
                { 
                    _cts?.Cancel(); 
                    _ws.Dispose(); 
                } 
                catch { }
                finally 
                { 
                    _ws = null; 
                    _cts = null;
                    // Enqueue OnClose event to main thread
                    lock (_queueLock)
                    {
                        _eventQueue.Enqueue(() => {
                            OnClose?.Invoke();
                            Debug.Log("[Network] Closed.");
                        });
                    }
                }
            }
        }

        // Clean up Lua callbacks to avoid Dispose error
        public void CleanupCallbacks()
        {
            OnConnect = null;
            OnClose = null;
            OnMessage = null;
            OnMessageObj = null;
            OnError = null;
        }

        private void Update()
        {
            lock (_queueLock)
            {
                // Dispatch Events
                while (_eventQueue.Count > 0)
                {
                    var action = _eventQueue.Dequeue();
                    action?.Invoke();
                }

                // Dispatch Messages
                while (_msgQueue.Count > 0)
                {
                    byte[] msg = _msgQueue.Dequeue();
                    
                    // Parse Protocol: [ProtoID(4) + Body]
                    if (msg.Length >= 4)
                    {
                        // Read ID
                        int id = 0;
                        if (BitConverter.IsLittleEndian)
                        {
                            byte[] idBytes = new byte[4];
                            Array.Copy(msg, 0, idBytes, 0, 4);
                            Array.Reverse(idBytes);
                            id = BitConverter.ToInt32(idBytes, 0);
                        }
                        else
                        {
                            id = BitConverter.ToInt32(msg, 0);
                        }

                        // Read Body
                        byte[] body = new byte[msg.Length - 4];
                        Array.Copy(msg, 4, body, 0, body.Length);

                        // Deserialize
                        if (_protocolHelper != null)
                        {
                            Type type = _protocolHelper.GetTypeById(id);
                            if (type != null)
                            {
                                object obj = _protocolHelper.Deserialize(type, body);
                                if (obj != null)
                                {
                                    OnMessageObj?.Invoke(id, obj);
                                }
                            }
                            else
                            {
                                Debug.LogWarning($"[Network] Unknown Proto ID: {id}");
                                OnMessage?.Invoke(msg);
                            }
                        }
                        else
                        {
                            OnMessage?.Invoke(msg);
                        }
                    }
                }
            }
        }
        
        private void OnDestroy()
        {
            CleanupCallbacks();
            Close();
        }
    }
}