using System;
using System.Collections.Generic;
using SimpleRobots.Commands.Data;

namespace SimpleRobots.Commands.Helpers
{
    public class NodeCommandFactory
    {
        private readonly Dictionary<NodeCommandType, Func<INodeCommand<INodeData>>> m_factories =
            new()
            {
                { NodeCommandType.Move, () => new MoveCommand(new MoveCommandData()) },
                { NodeCommandType.RendererColor, () => new RendererColorCommand(new RendererColorData()) },
                { NodeCommandType.Rotate, () => new RotateCommand(new RotateCommandData()) }
            };

        public INodeCommand<INodeData> CreateCommand(NodeCommandType type)
        {
            if (m_factories.TryGetValue(type, out var factory))
                return factory();

            throw new ArgumentException($"Unknown command type: {type}", nameof(type));
        }
    }
}