using System.Collections;
using System.Collections.Generic;
using SimpleRobots.Core.Connections;
using SimpleRobots.Core.Node;
using UnityEditor;

namespace SimpleRobots.Controllers
{
    public sealed class ConnectionPointController
    {
        public List<ConnectionPoint> ConnectionPoints = new();

        private bool m_isDraggingLine;
        private Node m_activeNode;
        private ConnectionLine m_tmpLine;
        private ConnectionPoint m_activeConnectionPoint;

        public ConnectionPointController()
        {
            m_tmpLine = new ConnectionLine();
            NodeEditorInputController.LeftMouseClicked += CreateLine;
        }

        public void UpdateConnections()
        {
            if (!m_isDraggingLine) return;
            
            UpdateTemporaryLine();
            DrawTemporaryLine();
        }


        private void InitiateLineCreation()
        {
            foreach (ConnectionPoint connectionPoint in ConnectionPoints)
            {
                if (!connectionPoint.IsMouseOver(NodeEditorInputController.GetMousePosition())
                    || m_isDraggingLine
                    || connectionPoint.IsConnected()) continue;
                
                m_activeConnectionPoint = connectionPoint;
                m_activeNode = connectionPoint.ParentNode;
                m_isDraggingLine = true;
                m_tmpLine = new ConnectionLine(m_activeConnectionPoint.GetCenter(),
                    NodeEditorInputController.GetMousePosition());
                return;
            }
        }

        private void FinishLineCreation()
        {
            foreach (ConnectionPoint connectionPoint in ConnectionPoints)
            {
                if (m_activeConnectionPoint == connectionPoint
                    || m_activeNode == connectionPoint.ParentNode
                    || m_activeConnectionPoint.ConnectionPointType == connectionPoint.ConnectionPointType
                    || !connectionPoint.IsMouseOver(NodeEditorInputController.GetMousePosition())
                    || connectionPoint.IsConnected()) continue;
                
                m_activeConnectionPoint.CreateConnection(connectionPoint);
                connectionPoint.CreateConnection(m_activeConnectionPoint);
                m_tmpLine = new ConnectionLine(m_tmpLine.StartPoint, NodeEditorInputController.GetMousePosition());
                m_isDraggingLine = false;
                m_activeConnectionPoint = null;
                return;
            }

            m_isDraggingLine = false;
            m_activeConnectionPoint = null;
            m_activeNode = null;
        }


        private void UpdateTemporaryLine()
        {
            m_tmpLine = new ConnectionLine(m_tmpLine.StartPoint, NodeEditorInputController.GetMousePosition());
        }

        private void DrawTemporaryLine()
        {
            Handles.DrawLine(m_tmpLine.StartPoint, m_tmpLine.EndPoint);
        }

        private void CreateLine()
        {
            switch (m_isDraggingLine)
            {
                case false:
                    InitiateLineCreation();
                    return;
                case true:
                    FinishLineCreation();
                    break;
            }
        }
    }
}