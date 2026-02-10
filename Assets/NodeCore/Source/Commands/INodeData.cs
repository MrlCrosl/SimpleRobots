using DG.Tweening;
using Newtonsoft.Json;

namespace SimpleRobots.Commands
{
    public interface INodeData
    {
        [JsonProperty] float Duration { get; set; }
        [JsonProperty] Ease Ease { get; set; }

        void RenderData();
    }
}