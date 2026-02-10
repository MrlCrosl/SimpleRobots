using SimpleRobots.Core.Node;
using UnityEditor;
using UnityEngine;

namespace SimpleRobots.Renderers
{
    [CustomEditor(typeof(NodeCore))]
    public class NodeCoreInspector : Editor
    {
        private bool m_isInitialized;

        public override void OnInspectorGUI()
        {
            NodeCore nodeCore = (NodeCore)target;

            EditorGUILayout.LabelField("GUID", nodeCore.Guid);

            InitializeGuid(nodeCore);

            if (GUILayout.Button("Open Node Editor"))
            {
                NodeEditorWindow.Show(nodeCore.Guid);
            }
        }

        private void InitializeGuid(NodeCore nodeCore)
        {
            if (m_isInitialized)
            {
                return;
            }

            if (!string.IsNullOrEmpty(nodeCore.Guid)) return;
            nodeCore.SetGuid(System.Guid.NewGuid().ToString());
            m_isInitialized = true;
        }

    }
}