using System;
using UnityEngine;

namespace SimpleRobots.Commands
{
    public interface INodeCommand<out T> where T : INodeData
    {
        Action Completed { get; set; }
        void Execute(GameObject target);
        T GetNodeData();
    }
}