using System;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
using CloudWing.Core;

namespace CloudWing.Net
{
    /// <summary>网络客户端：TCP 连接 Netty 服务端，Protobuf 序列化。
    /// 服务端权威：客户端只发 InputFrame（tilt/pitch/flap），收 Frame（所有玩家状态）。
    /// 断线 60 秒内可重连，超时按 DNF 处理。</summary>
    public class NetClient : MonoBehaviour
    {
        [Header("Connection")]
        [SerializeField] private string host = "127.0.0.1";
        [SerializeField] private int port = 9090;
        [SerializeField] private ulong playerId = 10001;

        [Header("Room")]
        [SerializeField] private string roomId = "room_default";

        private TcpClient _tcp;
        private NetworkStream _stream;
        private readonly List<PlayerInterpolator> _interpolators = new();
        private bool _connected;
        private float _disconnectTime;

        /// <summary>外部设置输入量（由 InputController 调用）</summary>
        public void SetInput(float tilt, float pitch, bool flap, bool emergencyFlap)
        {
            if (!_connected) return;
            var data = ProtoCodec.EncodeInput(playerId, tilt, pitch, flap, emergencyFlap);
            _stream.Write(data, 0, data.Length);
        }

        /// <summary>连接服务端</summary>
        public void Connect()
        {
            try
            {
                _tcp = new TcpClient();
                _tcp.Connect(host, port);
                _stream = _tcp.GetStream();
                _connected = true;
                Debug.Log($"[NetClient] Connected to {host}:{port}");

                // 发送 RoomJoin
                var join = ProtoCodec.EncodeRoomJoin(playerId, roomId);
                _stream.Write(join, 0, join.Length);

                // 启动收发线程
                var recvThread = new System.Threading.Thread(ReceiveLoop);
                recvThread.IsBackground = true;
                recvThread.Start();
            }
            catch (Exception e)
            {
                Debug.LogError($"[NetClient] Connect failed: {e.Message}");
                _connected = false;
            }
        }

        /// <summary>断开连接</summary>
        public void Disconnect()
        {
            if (!_connected) return;
            _disconnectTime = Time.time;
            _connected = false;
            try { _stream?.Close(); _tcp?.Close(); } catch { }
            Debug.Log("[NetClient] Disconnected");
        }

        /// <summary>重连（60 秒内有效）</summary>
        public bool TryReconnect()
        {
            if (_connected) return true;
            if (Time.time - _disconnectTime > RoomSync.ReconnectWindow) return false;
            Connect();
            return _connected;
        }

        public bool IsConnected => _connected;
        public bool CanReconnect => !_connected && Time.time - _disconnectTime < RoomSync.ReconnectWindow;

        /// <summary>接收循环：解析 Frame → 缓存到插值器</summary>
        private void ReceiveLoop()
        {
            var buf = new byte[4096];
            while (_connected && _tcp.Connected)
            {
                try
                {
                    if (_stream.DataAvailable)
                    {
                        var read = _stream.Read(buf, 0, buf.Length);
                        if (read == 0) break; // 服务端关闭

                        // 解析 Protobuf 消息
                        var frame = ProtoCodec.DecodeFrame(new byte[] { buf, 0, read });
                        OnFrameReceived(frame);
                    }
                    System.Threading.Thread.Sleep(16); // ~60fps 读取
                }
                catch (Exception e)
                {
                    Debug.LogError($"[NetClient] Receive error: {e.Message}");
                    break;
                }
            }
            _connected = false;
        }

        /// <summary>收到服务端 Frame：分发到插值器</summary>
        private void OnFrameReceived(Frame frame)
        {
            foreach (var ps in frame.Players)
            {
                var interp = _interpolators.Find(p => p.PlayerId == ps.PlayerId);
                if (interp == null)
                {
                    interp = new PlayerInterpolator { PlayerId = ps.PlayerId };
                    _interpolators.Add(interp);
                }
                interp.OnServerTick(ps);
            }
        }

        /// <summary>客户端帧：插值所有玩家</summary>
        public void InterpolateAll(float dt)
        {
            foreach (var interp in _interpolators)
                interp.Interpolate(dt);
        }

        /// <summary>获取所有玩家插值状态</summary>
        public List<PlayerInterpolator> GetInterpolators() => _interpolators;

        /// <summary>获取自己的插值器</summary>
        public PlayerInterpolator GetSelf() =>
            _interpolators.Find(p => p.PlayerId == playerId);
    }
}
