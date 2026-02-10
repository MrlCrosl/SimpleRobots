using Newtonsoft.Json;
using SimpleRobots.Commands;
using UnityEngine;

namespace SimpleRobots.Json
{
    public class JsonNodeData
    {
        public int Id { get; }

        [JsonConverter(typeof(Vector3Converter))]
        public Vector3 NodePos { get; }

        public INodeCommand<INodeData> NodeCommand { get; }
        public int NextNodeId { get; }
        public int PreviousNodeId { get; }

        public JsonNodeData(int id, Vector3 nodePos, INodeCommand<INodeData> nodeCommand, int nextNodeId,
            int previousNodeId)
        {
            Id = id;
            NodePos = nodePos;
            NodeCommand = nodeCommand;
            NextNodeId = nextNodeId;
            PreviousNodeId = previousNodeId;
        }


    }
}