using UnityEngine;

namespace SimpleRobots.Core.Node
{
    public interface INode
    {
        int Id { get; }
        Rect Rect { get; set; }
        bool IsStartNode { get; }
        bool HasConnection();
        void UpdatePosition(Vector2 delta);
    }
}