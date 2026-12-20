using System.Collections.Generic;
using UnityEngine;
using CloudWing.Core;
using CloudWing.Input;

namespace CloudWing.Net
{
    /// <summary>联网竞速管理器：串联 NetClient + InputController + 插值渲染。
    /// 挂载到场景级 GameObject 上，GameBootstrap 在联网模式下启用。</summary>
    public class NetworkRaceManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private NetClient netClient;
        [SerializeField] private InputController inputController;
        [SerializeField] private GliderController gliderController;

        [Header("Other Players")]
        [SerializeField] private GameObject playerPrefab; // 其他玩家模型 prefab

        private readonly Dictionary<ulong, GameObject> _otherPlayers = new();

        private void Update()
        {
            if (!netClient.IsConnected) return;

            // 1) 发送输入
            netClient.SetInput(
                inputController.Tilt,
                inputController.Pitch,
                inputController.Flap,
                inputController.EmergencyFlap
            );

            // 2) 插值所有玩家
            netClient.InterpolateAll(Time.deltaTime);

            // 3) 渲染其他玩家
            RenderOtherPlayers();
        }

        private void RenderOtherPlayers()
        {
            var interps = netClient.GetInterpolators();
            var seen = new HashSet<ulong>();

            foreach (var interp in interps)
            {
                if (interp.PlayerId == netClient.playerId) continue; // 跳过自己
                seen.Add(interp.PlayerId);

                if (!_otherPlayers.TryGetValue(interp.PlayerId, out var go))
                {
                    // 生成其他玩家模型
                    if (playerPrefab != null)
                    {
                        go = Instantiate(playerPrefab);
                        _otherPlayers[interp.PlayerId] = go;
                    }
                    else continue;
                }

                // 更新位置（插值）
                go.transform.position = interp.CurrentPos;
                go.transform.rotation = interp.CurrentRot;
            }

            // 清理已离开的玩家
            var toRemove = new List<ulong>();
            foreach (var kvp in _otherPlayers)
                if (!seen.Contains(kvp.Key)) toRemove.Add(kvp.Key);
            foreach (var id in toRemove)
            {
                Destroy(_otherPlayers[id]);
                _otherPlayers.Remove(id);
            }
        }

        /// <summary>断线重连检测</summary>
        private void LateUpdate()
        {
            if (!netClient.IsConnected && netClient.CanReconnect)
            {
                Debug.Log("[NetworkRaceManager] Attempting reconnect...");
                netClient.TryReconnect();
            }
        }
    }
}
