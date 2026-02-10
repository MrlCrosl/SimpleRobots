using System;
using DG.Tweening;
using Newtonsoft.Json;
using SimpleRobots.Commands.Data;
using UnityEngine;

namespace SimpleRobots.Commands
{
    public sealed class RendererColorCommand : INodeCommand<INodeData>
    {
        public Action Completed { get; set; }

        [JsonProperty] private RendererColorData m_rendererColorData;

        public RendererColorCommand(RendererColorData rendererColorData)
        {
            m_rendererColorData = rendererColorData;
        }

        public void Execute(GameObject gameObject)
        {
            if (gameObject.TryGetComponent(out Renderer renderer))
            {
                Debug.Log($"Execute RendererColorCommand for gameObject {gameObject.name}");
                renderer.material.DOColor(m_rendererColorData.TargetColor, m_rendererColorData.Duration)
                    .SetEase(m_rendererColorData.Ease).OnComplete(() => Completed?.Invoke());
                ;
            }
            else
            {
                Debug.LogError("Renderer not found");
            }

        }

        public INodeData GetNodeData()
        {
            return m_rendererColorData;
        }

    }
}