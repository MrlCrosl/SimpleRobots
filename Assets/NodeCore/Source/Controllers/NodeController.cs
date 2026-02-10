using System;
using System.Collections.Generic;
using System.Linq;
using SimpleRobots.Commands;
using SimpleRobots.Commands.Helpers;
using SimpleRobots.Core.Connections;
using SimpleRobots.Core.Node;
using SimpleRobots.Json;
using SimpleRobots.Renderers;
using UnityEngine;

namespace SimpleRobots.Controllers
{
    public sealed class NodeController
    {
        public readonly List<Node> Nodes = new();

        private Rect m_nodeRect = new(100, 100, 250, 150);
        private readonly ConnectionPointController m_connectionPointController;
        private readonly NodeCommandFactory m_nodeCommandFactory = new();

        public NodeController(List<JsonNodeData> jsonNodeData)
        {
            SidebarRenderer.OnAddNode += AddNode;
            m_connectionPointController = new ConnectionPointController();
            if (jsonNodeData == null) return;
            
            foreach (JsonNodeData jsonNode in jsonNodeData)
            {
                AddNode(jsonNode);
            }

            CreateInitialConnections();

        }

        public void UpdatePositions(Vector2 delta)
        {
            foreach (Node node in Nodes)
            {
                node.UpdatePosition(delta);
            }

            m_connectionPointController.UpdateConnections();
        }


        private void AddNode(JsonNodeData jsonNodeData)
        {
            Rect nodeRect = new Rect(jsonNodeData.NodePos, m_nodeRect.size);
            AddNodeInternal(jsonNodeData.Id, nodeRect, jsonNodeData.NodeCommand,
                jsonNodeData.NodeCommand.GetType().Name);
        }

        private void AddNode(NodeCommandType nodeType)
        {
            INodeCommand<INodeData> nodeCommand = m_nodeCommandFactory.CreateCommand(nodeType);
            int newNodeId = Guid.NewGuid().GetHashCode();
            AddNodeInternal(newNodeId, m_nodeRect, nodeCommand, nodeType.ToString());
        }

        private void AddNodeInternal(int nodeId, Rect nodeRect, INodeCommand<INodeData> nodeCommand, string commandName)
        {
            Node node = new Node(nodeId, nodeRect, commandName, nodeCommand, Nodes.Count == 0);
            Nodes.Add(node);
            node.NodeRemoved += RemoveNode;
            UpdateConnectionPoints();
        }

        private void UpdateConnectionPoints()
        {
            m_connectionPointController.ConnectionPoints = Nodes
                .SelectMany(x => new[] { x.InConnectionPoint, x.OutConnectionPoint })
                .ToList();
        }

        private void RemoveNode(int id)
        {
            Node node = Nodes.FirstOrDefault(x => x.Id == id);
            Nodes.Remove(node);
            if (node != null && node.IsStartNode && Nodes.Count > 0)
            {
                Nodes.First().MakeNodeAsStart();
            }

            if (node == null) return;
            {
                node.NodeRemoved -= RemoveNode;
                m_connectionPointController.ConnectionPoints = Nodes
                    .SelectMany(x => new[] { x.InConnectionPoint, x.OutConnectionPoint })
                    .ToList();

                foreach (ConnectionPoint connectionPoint in m_connectionPointController.ConnectionPoints)
                {
                    if (connectionPoint.ConnectedNode == node)
                    {
                        connectionPoint.ConnectedNode = null;
                    }
                }
            }
        }

        private void CreateInitialConnections()
        {
            for (int i = 0; i < Nodes.Count; i++)
            {
                if (i >= Nodes.Count - 1) continue;
                
                Nodes[i].OutConnectionPoint
                    .CreateConnection(Nodes[i + 1].InConnectionPoint);
                Nodes[i + 1].InConnectionPoint
                    .CreateConnection(Nodes[i].OutConnectionPoint);
            }
        }

    }
}