@echo off
echo Installing dependencies...
pip install websockets asyncio

echo Starting Python Server...
echo HTTP: http://127.0.0.1:8080
echo WebSocket: ws://127.0.0.1:8888
python server.py
pause
