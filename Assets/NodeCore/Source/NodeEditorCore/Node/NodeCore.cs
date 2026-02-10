using System.Collections.Generic;
using SimpleRobots.Commands;
using SimpleRobots.Commands.Helpers;
using SimpleRobots.Json;
using UnityEngine;

namespace SimpleRobots.Core.Node
{
    public sealed class NodeCore : MonoBehaviour
    {
        [SerializeField] private string m_guid;

        private readonly List<INodeCommand<INodeData>> m_nodeCommands = new();
        private readonly NodeSerializer m_nodeSerializer = new();
        public string Guid => m_guid;

        public void SetGuid(string guid)
        {
            m_guid = guid;
        }

        private void Start()
        {
            List<JsonNodeData> nodes = m_nodeSerializer.Deserialize(m_guid);

            foreach (JsonNodeData node in nodes)
            {
                m_nodeCommands.Add(node.NodeCommand);
            }

            CommandExecutor commandExecutor = new CommandExecutor(gameObject, m_nodeCommands);
            commandExecutor.ExecuteCommands();
        }
    }
}