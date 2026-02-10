using UnityEngine;

namespace SimpleRobots.Core.Connections
{
    public struct ConnectionLine
    {
        public Vector2 EndPoint { get; }

        public Vector2 StartPoint { get; }

        public ConnectionLine(Vector2 mStartPoint, Vector2 mEndPoint)
        {
            StartPoint = mStartPoint;
            EndPoint = mEndPoint;
        }
    }
}