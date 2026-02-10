

using SimpleRobots.Core.Node;
using UnityEngine;

namespace SimpleRobots.Core.Connections
{
    public sealed class ConnectionPoint : IPointerOver
    {
        public Node.Node ConnectedNode;

        private Rect m_rect;
        private readonly float m_pointSize = 15f;
        private readonly Texture2D m_pointTexture = new(1, 1);

        public ConnectionPointType ConnectionPointType { get; }

        public Node.Node ParentNode { get; }

        public ConnectionPoint(Node.Node parentNode, ConnectionPointType connectionPointType)
        {
            ParentNode = parentNode;
            ConnectionPointType = connectionPointType;
            m_pointTexture = new Texture2D(1, 1);
        }

        public void RenderConnectionPoint()
        {
            Vector2 connectionPointPos = CalculateConnectionPointPosition();
            m_rect = new Rect(connectionPointPos.x, connectionPointPos.y - m_pointSize / 2, m_pointSize, m_pointSize);

            Color pointColor = ConnectedNode != null ? Color.green : Color.gray;
            DrawConnectionPointTexture(pointColor);
        }

        public Vector2 GetCenter()
        {
            return m_rect.center;
        }

        public void CreateConnection(ConnectionPoint connectionPoint)
        {
            if (connectionPoint.ConnectionPointType == ConnectionPointType.In)
            {
                ParentNode.OutConnectionPoint.ConnectedNode = connectionPoint.ParentNode;
            }
            else
            {
                ParentNode.InConnectionPoint.ConnectedNode = connectionPoint.ParentNode;
            }
        }

        public void RemoveConnection()
        {
            if (ConnectionPointType == ConnectionPointType.In)
            {
                ParentNode.OutConnectionPoint.ConnectedNode = null;
            }
            else
            {
                ParentNode.InConnectionPoint.ConnectedNode = null;
            }

            ConnectedNode = null;
        }

        public bool IsMouseOver(Vector2 mousePosition)
        {
            return m_rect.Contains(mousePosition);
        }

        public bool IsConnected()
        {
            return ConnectedNode != null;
        }

        private Vector2 CalculateConnectionPointPosition()
        {
            switch (ConnectionPointType)
            {
                case ConnectionPointType.In:
                    return new Vector2(ParentNode.Rect.x - m_pointSize,
                        ParentNode.Rect.y + ParentNode.Rect.height / 2);
                case ConnectionPointType.Out:
                    return new Vector2(ParentNode.Rect.x + ParentNode.Rect.width,
                        ParentNode.Rect.y + ParentNode.Rect.height / 2);
                default:
                    return Vector2.zero;
            }
        }

        private void DrawConnectionPointTexture(Color color)
        {
            m_pointTexture.SetPixel(0, 0, color);
            m_pointTexture.Apply();
            GUI.DrawTexture(m_rect, m_pointTexture, ScaleMode.StretchToFill, true);
        }
    }
}