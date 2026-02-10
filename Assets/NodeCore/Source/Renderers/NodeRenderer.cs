using SimpleRobots.Core.Node;
using UnityEditor;
using UnityEngine;

namespace SimpleRobots.Renderers
{
    public class NodeRenderer
    {
        private readonly GUIStyle m_nodeStyle = new("window");
        private GUIStyle closeButtonStyle = new(GUI.skin.button) { normal = { textColor = Color.red } };

        public void Render(Node node)
        {
            string titlePrefix = node.IsStartNode ? "START NODE - " : "";
            node.Rect = GUI.Window(node.Id, node.Rect, _ => WindowFunction(node), $"{titlePrefix}{node.Title} ",
                m_nodeStyle);
            DrawConnectionLines(node);
            node.InConnectionPoint.RenderConnectionPoint();
            node.OutConnectionPoint.RenderConnectionPoint();
        }

        private void WindowFunction(Node node)
        {
            DrawCloseButton(node);
            node.NodeCommand.GetNodeData().RenderData();
            GUI.DragWindow();
        }

        private void DrawCloseButton(Node node)
        {
            Rect closeButtonRect = new Rect(node.Rect.width - 20, 0, 20, 20);
            if (!GUI.Button(closeButtonRect, "X", closeButtonStyle)) return;
            
            node.InConnectionPoint.RemoveConnection();
            node.OutConnectionPoint.RemoveConnection();
            node.NodeRemoved?.Invoke(node.Id);
        }

        private void DrawConnectionLines(Node node)
        {
            if (node.OutConnectionPoint.ConnectedNode != null)
            {
                Handles.DrawLine(node.OutConnectionPoint.GetCenter(),
                    node.OutConnectionPoint.ConnectedNode.InConnectionPoint.GetCenter());
            }

            if (node.InConnectionPoint.ConnectedNode != null)
            {
                Handles.DrawLine(node.InConnectionPoint.GetCenter(),
                    node.InConnectionPoint.ConnectedNode.OutConnectionPoint.GetCenter());
            }
        }
    }
}