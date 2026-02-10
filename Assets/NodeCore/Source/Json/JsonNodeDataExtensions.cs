using System.Collections.Generic;
using System.Linq;

namespace SimpleRobots.Json
{
    public static class JsonNodeDataExtensions
    {
        public static void SortByNodeOrder(this List<JsonNodeData> nodes)
        {
            List<JsonNodeData> sorted = new List<JsonNodeData>();
            Dictionary<int, JsonNodeData> nodeDict = nodes.ToDictionary(node => node.Id);

            JsonNodeData start = nodes.FirstOrDefault(node => !nodeDict.ContainsKey(node.PreviousNodeId));

            while (start != null)
            {
                sorted.Add(start);
                start = nodeDict.ContainsKey(start.NextNodeId) ? nodeDict[start.NextNodeId] : null;
            }
        }
    }
}