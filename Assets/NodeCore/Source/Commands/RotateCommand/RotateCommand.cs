using System;
using DG.Tweening;
using Newtonsoft.Json;
using SimpleRobots.Commands.Data;
using UnityEngine;

namespace SimpleRobots.Commands
{
    public sealed class RotateCommand : INodeCommand<INodeData>
    {
        public Action Completed { get; set; }

        [JsonProperty] private RotateCommandData m_rotateCommandData;

        public RotateCommand(RotateCommandData rotateCommandData)
        {
            m_rotateCommandData = rotateCommandData;
        }

        public void Execute(GameObject gameObject)
        {
            Debug.Log($"Execute RotateCommand for gameObject{gameObject.name}");
            gameObject.transform
                .DORotate(m_rotateCommandData.TargetRotation, m_rotateCommandData.Duration,
                    m_rotateCommandData.RotateMode)
                .SetEase(m_rotateCommandData.Ease).OnComplete(() => Completed?.Invoke());
            ;
        }

        public INodeData GetNodeData()
        {
            return m_rotateCommandData;
        }
    }
}