using UnityEngine;

namespace SimpleRobots.Core.Node
{
    public interface IPointerOver
    {
        bool IsMouseOver(Vector2 mousePosition);
    }
}