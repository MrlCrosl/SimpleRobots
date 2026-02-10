using System.Collections.Generic;
using UnityEngine;

namespace SimpleRobots.Commands.Helpers
{
    public sealed class CommandExecutor
    {
        private readonly Queue<INodeCommand<INodeData>> m_commands;
        private readonly GameObject m_gameObject;

        public CommandExecutor(GameObject mGameObject, IEnumerable<INodeCommand<INodeData>> commands)
        {
            m_gameObject = mGameObject;
            m_commands = new Queue<INodeCommand<INodeData>>(commands);
        }

        public void ExecuteCommands()
        {
            if (m_commands.Count > 0)
            {
                ExecuteNextCommand();
            }
        }

        private void ExecuteNextCommand()
        {
            if (m_commands.Count == 0)
            {
                return;
            }

            INodeCommand<INodeData> command = m_commands.Dequeue();
            command.Completed += OnCommandCompleted;
            command.Execute(m_gameObject);
        }

        private void OnCommandCompleted()
        {
            if (m_commands.Count <= 0) return;
            
            INodeCommand<INodeData> command = m_commands.Peek();
            
            if (command == null) return;
            command.Completed -= OnCommandCompleted;
            ExecuteNextCommand();
        }
    }
}