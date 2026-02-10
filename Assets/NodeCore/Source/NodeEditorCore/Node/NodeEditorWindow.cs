using System.Collections.Generic;
using System.Linq;
using SimpleRobots.Controllers;
using SimpleRobots.Json;
using SimpleRobots.Renderers;
using UnityEditor;
using UnityEngine;

namespace SimpleRobots.Core.Node
{
    public class NodeEditorWindow : EditorWindow
    {
        private SidebarRenderer m_sidebarRenderer;
        private NodeController m_nodeController;
        private NodeRenderer m_nodeRenderer;
        private NodeSerializer m_nodeSerializer;

        private static string m_guid;

        public static void Show(string guid)
        {
            m_guid = guid;
            GetWindow(typeof(NodeEditorWindow));
        }

        private void OnEnable()
        {
            m_sidebarRenderer = new SidebarRenderer();
            m_nodeSerializer = new NodeSerializer();
            m_nodeRenderer = new NodeRenderer();
            List<JsonNodeData> nodes = m_nodeSerializer.Deserialize(m_guid);
            m_nodeController = new NodeController(nodes);
        }

        private void OnDisable()
        {
            m_nodeSerializer.Serialize(m_nodeController.Nodes, m_guid);
        }

        private void OnGUI()
        {
            NodeEditorInputController.UpdateInput();
            RenderUI();
            m_nodeController.UpdatePositions(NodeEditorInputController.DragMDelta);
            HandleCursor();
            Repaint();
        }

        private void RenderUI()
        {
            BeginWindows();
            foreach (Node node in m_nodeController.Nodes)
            {
                m_nodeRenderer.Render(node);
            }

            EndWindows();
            m_sidebarRenderer.Render();
            DrawNotConnectedNodesWarning();
        }

        private void HandleCursor()
        {
            EditorGUIUtility.AddCursorRect(new Rect(0, 0, position.width, position.height),
                NodeEditorInputController.IsDragging ? MouseCursor.Pan : MouseCursor.Arrow);
        }

        private void DrawNotConnectedNodesWarning()
        {
            GUILayout.FlexibleSpace();

            bool hasNotConnectedNodes = m_nodeController.Nodes.Skip(1).ToList().Any(node => !node.HasConnection());
            if (m_nodeController.Nodes.Count > 1 && hasNotConnectedNodes)
            {
                EditorGUILayout.HelpBox("Warning! Not connected nodes will be not saved.", MessageType.Warning);
            }
        }
    }
}