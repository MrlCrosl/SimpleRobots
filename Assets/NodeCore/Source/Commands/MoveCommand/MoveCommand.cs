using System;
using DG.Tweening;
using Newtonsoft.Json;
using SimpleRobots.Commands.Data;
using UnityEngine;

namespace SimpleRobots.Commands
{
    public sealed class MoveCommand : INodeCommand<INodeData>
    {
        public Action Completed { get; set; }

        [JsonProperty] private MoveCommandData m_moveCommandData;

        public MoveCommand(MoveCommandData moveCommandData)
        {
            m_moveCommandData = moveCommandData;
        }

        public void Execute(GameObject gameObject)
        {
            Debug.Log($"Execute MoveCommand for gameObject {gameObject.name}");
            gameObject.transform.DOMove(m_moveCommandData.TargetPosition, m_moveCommandData.Duration)
                .SetEase(m_moveCommandData.Ease).OnComplete(() => Completed?.Invoke());
        }

        public INodeData GetNodeData()
        {
            return m_moveCommandData;
        }
    }
}