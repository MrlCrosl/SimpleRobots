using System;
using SimpleRobots.Commands;
using SimpleRobots.Core.Connections;
using UnityEngine;

namespace SimpleRobots.Core.Node
{
    public sealed class Node : INode
    {
        public Action<int> NodeRemoved;
        public readonly INodeCommand<INodeData> NodeCommand;

        public int Id { get; }
        public Rect Rect { get; set; }

        public bool IsStartNode { get; private set; }

        public ConnectionPoint InConnectionPoint { get; }

        public ConnectionPoint OutConnectionPoint { get; }

        public string Title { get; }


        public Node(int mID, Rect mRect, string mTitle, INodeCommand<INodeData> nodeCommand, bool startNode = false)
        {
            Id = mID;
            Rect = mRect;
            Title = mTitle;
            InConnectionPoint = new ConnectionPoint(this, ConnectionPointType.In);
            OutConnectionPoint = new ConnectionPoint(this, ConnectionPointType.Out);
            NodeCommand = nodeCommand;
            IsStartNode = startNode;

            if (IsStartNode)
            {
                MakeNodeAsStart();
            }
        }


        public void UpdatePosition(Vector2 delta)
        {
            Rect updatedNodeRect = new Rect(
                Rect.position.x + delta.x,
                Rect.position.y + delta.y,
                Rect.width,
                Rect.height
            );

            Rect = updatedNodeRect;
        }

        public bool HasConnection()
        {
            bool hasConnection = InConnectionPoint.ConnectedNode != null || OutConnectionPoint.ConnectedNode != null;
            return hasConnection;
        }

        public void MakeNodeAsStart()
        {
            IsStartNode = true;
        }

    }
}