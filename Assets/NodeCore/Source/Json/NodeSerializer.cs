using System.Collections.Generic;
using Newtonsoft.Json;
using SimpleRobots.Core.Node;

namespace SimpleRobots.Json
{
    public class NodeSerializer
    {
        private readonly JsonSerializerSettings m_settings = new()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        };

        public List<JsonNodeData> Deserialize(string guid)
        {
            string json = FileResourceController.LoadStringFromFile(guid);
            return json != "" ? JsonConvert.DeserializeObject<List<JsonNodeData>>(json, m_settings) : null;
        }

        public void Serialize(List<Node> nodes, string guid)
        {
            List<JsonNodeData> jsonNodeDatas = new List<JsonNodeData>();
            foreach (Node node in nodes)
            {
                if (!node.HasConnection() && !node.IsStartNode)
                {
                    continue;
                }

                JsonNodeData jsonNodeData = new JsonNodeData(
                    node.Id, node.Rect.position, node.NodeCommand,
                    node.OutConnectionPoint.ConnectedNode?.Id ?? -1,
                    node.InConnectionPoint.ConnectedNode?.Id ?? -1);
                jsonNodeDatas.Add(jsonNodeData);
            }

            jsonNodeDatas.SortByNodeOrder();
            string json = JsonConvert.SerializeObject(jsonNodeDatas, Formatting.Indented, m_settings);
            FileResourceController.SaveStringToFile(json, guid);
        }
    }
}