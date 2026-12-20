using System;
using System.Collections.Generic;
using UnityEngine;
using CloudWing.Core;

namespace CloudWing.Net
{
    /// <summary>Protobuf 编解码器：把 RaceState 序列化为 InputFrame 发出去，
    /// 把服务端 Frame 反序列化后分发给各玩家插值器。
    /// 使用 Google.Protobuf（与服务端一致）。</summary>
    public static class ProtoCodec
    {
        /// <summary>编码 InputFrame（客户端 → 服务端）</summary>
        public static byte[] EncodeInput(ulong playerId, float tilt, float pitch, bool flap, bool emergencyFlap)
        {
            var msg = new InputFrame
            {
                PlayerId = playerId,
                Tilt = tilt,
                Pitch = pitch,
                Flap = flap,
                EmergencyFlap = emergencyFlap,
            };
            return msg.ToByteArray();
        }

        /// <summary>解码 Frame（服务端 → 客户端）</summary>
        public static Frame DecodeFrame(byte[] data)
        {
            return Frame.Parser.ParseFrom(data);
        }

        /// <summary>解码 RoomState</summary>
        public static RoomState DecodeRoomState(byte[] data)
        {
            return RoomState.Parser.ParseFrom(data);
        }

        /// <summary>编码 RoomJoin</summary>
        public static byte[] EncodeRoomJoin(ulong playerId, string roomId)
        {
            return new RoomJoin { PlayerId = playerId, RoomId = roomId }.ToByteArray();
        }

        /// <summary>编码 RoomLeave</summary>
        public static byte[] EncodeRoomLeave(ulong playerId)
        {
            return new RoomLeave { PlayerId = playerId }.ToByteArray();
        }
    }

    /// <summary>玩家插值器：服务端 20Hz 下发位置，客户端 60fps 插值平滑。</summary>
    public class PlayerInterpolator
    {
        public ulong PlayerId;
        public Vector3 CurrentPos;
        public Vector3 TargetPos;
        public Quaternion CurrentRot;
        public Quaternion TargetRot;
        public float Speed;
        public float WingForce;
        public float Altitude;
        public int Score;
        public int FinishRank;
        public bool Dnf;

        private readonly Queue<(Vector3 pos, Quaternion rot, float speed, float wingForce, float altitude, int score, int finishRank, bool dnf)> _buffer = new();
        private const float InterpSpeed = 8f; // 插值速度

        /// <summary>服务端 tick：缓存目标状态</summary>
        public void OnServerTick(PlayerState state)
        {
            _buffer.Enqueue((
                new Vector3(state.Pos.X, state.Pos.Y, state.Pos.Z),
                new Quaternion(state.Rot.X, state.Rot.Y, state.Rot.Z, state.Rot.W),
                state.Speed, state.WingForce, state.Altitude, state.Score, state.FinishRank, state.Dnf
            ));
            // 保留最近 3 个 tick 的缓冲
            while (_buffer.Count > 3) _buffer.Dequeue();
        }

        /// <summary>客户端帧：插值到目标位置</summary>
        public void Interpolate(float dt)
        {
            if (_buffer.Count == 0) return;
            var target = _buffer.Peek();
            CurrentPos = Vector3.Lerp(CurrentPos, target.pos, InterpSpeed * dt);
            CurrentRot = Quaternion.Slerp(CurrentRot, target.rot, InterpSpeed * dt);
            Speed = Mathf.Lerp(Speed, target.speed, InterpSpeed * dt);
            WingForce = Mathf.Lerp(WingForce, target.wingForce, InterpSpeed * dt);
            Altitude = Mathf.Lerp(Altitude, target.altitude, InterpSpeed * dt);
            Score = target.score;
            FinishRank = target.finishRank;
            Dnf = target.dnf;
        }
    }
}
