using System;
using SimpleRobots.Commands.Helpers;
using UnityEngine;

namespace SimpleRobots.Renderers
{
    public class SidebarRenderer
    {
        public static Action<NodeCommandType> OnAddNode;
        private const float SidebarWidth = 200f;
        private const float SidebarHeight = 2000f;

        public void Render()
        {
            Rect sidebarRect = new Rect(0, 0, SidebarWidth, SidebarHeight);
            GUILayout.BeginArea(sidebarRect);

            GUIStyle sidebarStyle = new GUIStyle(GUI.skin.box)
            {
                normal = { background = Texture2D.grayTexture }
            };

            GUI.Box(sidebarRect, GUIContent.none, sidebarStyle);

            if (GUILayout.Button("Add Move Node"))
            {
                OnAddNode?.Invoke(NodeCommandType.Move);
            }

            if (GUILayout.Button("Add Rotation Node"))
            {
                OnAddNode?.Invoke(NodeCommandType.Rotate);
            }

            if (GUILayout.Button("Add Renderer Color Node"))
            {
                OnAddNode?.Invoke(NodeCommandType.RendererColor);
            }

            GUILayout.EndArea();
        }

    }
}