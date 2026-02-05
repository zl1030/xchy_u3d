import asyncio
import websockets
import http.server
import socketserver
import threading
import os

# --- HTTP Server for Hotfix (Port 8080) ---
HTTP_PORT = 8080
WWW_DIR = os.path.join(os.path.dirname(__file__), "www")

class CustomHTTPHandler(http.server.SimpleHTTPRequestHandler):
    def __init__(self, *args, **kwargs):
        super().__init__(*args, directory=WWW_DIR, **kwargs)

def start_http_server():
    os.makedirs(WWW_DIR, exist_ok=True)
    with socketserver.TCPServer(("", HTTP_PORT), CustomHTTPHandler) as httpd:
        print(f"[HTTP] Serving at port {HTTP_PORT} (Dir: {WWW_DIR})")
        httpd.serve_forever()

# --- WebSocket Server for Game Logic (Port 8888) ---
WS_PORT = 8888

async def echo(websocket):
    print(f"[WS] New Connection: {websocket.remote_address}")
    try:
        async for message in websocket:
            print(f"[WS] Recv: {len(message)} bytes")
            # Mock Login Logic:
            # Assume first 4 bytes are proto ID, rest is protobuf body.
            # Here we just echo back a fake success response.
            
            # LoginReq ID = 1001 (0x000003E9) -> LoginRes ID = 1002 (0x000003EA)
            # Simple mock response: [ID:1002] + [Protobuf Body]
            
            # Mock LoginRes (RetCode=0, Msg="Success", Uid=123456)
            # Protobuf hex for this: 08 00 12 07 53 75 63 63 65 73 73 18 C0 84 3D
            
            # ID (1002 = 0x03EA) in Big Endian: 00 00 03 EA
            response_header = bytes([0x00, 0x00, 0x03, 0xEA])
            response_body = bytes([0x08, 0x00, 0x12, 0x07, 0x53, 0x75, 0x63, 0x63, 0x65, 0x73, 0x73, 0x18, 0xC0, 0x84, 0x3D])
            
            await websocket.send(response_header + response_body)
            print("[WS] Sent LoginRes")

    except websockets.exceptions.ConnectionClosed:
        print("[WS] Connection Closed")

async def start_ws_server():
    print(f"[WS] Serving at ws://localhost:{WS_PORT}")
    async with websockets.serve(echo, "localhost", WS_PORT):
        await asyncio.Future()  # run forever

if __name__ == "__main__":
    # Start HTTP in a separate thread
    t = threading.Thread(target=start_http_server, daemon=True)
    t.start()

    # Start WebSocket in main thread (asyncio)
    asyncio.run(start_ws_server())
