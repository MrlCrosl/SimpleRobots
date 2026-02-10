using System;
using UnityEngine;

namespace SimpleRobots.Controllers
{
    public static class NodeEditorInputController
    {
        public static Action LeftMouseClicked;

        private static bool m_leftMousePressed;
        private static Vector2 m_lastMousePosition;

        public static bool IsDragging { get; private set; }

        public static Vector2 DragMDelta { get; private set; }

        public static void UpdateInput()
        {
            Event e = Event.current;

            switch (e.type)
            {
                case EventType.MouseDown when e.button == 2:
                    IsDragging = true;
                    m_lastMousePosition = e.mousePosition;
                    DragMDelta = Vector2.zero;
                    break;
                case EventType.MouseUp when e.button == 2:
                    IsDragging = false;
                    DragMDelta = Vector2.zero;
                    break;
                case EventType.MouseDrag when IsDragging:
                    DragMDelta = e.mousePosition - m_lastMousePosition;
                    m_lastMousePosition = e.mousePosition;
                    break;
                case EventType.MouseDown when e.button == 0:
                    m_leftMousePressed = true;
                    break;
                case EventType.MouseUp when e.button == 0:
                    if (m_leftMousePressed)
                    {
                        LeftMouseClicked?.Invoke();
                    }

                    m_leftMousePressed = false;
                    break;
                default:
                    DragMDelta = Vector2.zero;
                    break;
            }
        }

        public static Vector2 GetMousePosition()
        {
            return Event.current.mousePosition;
        }
    }
}