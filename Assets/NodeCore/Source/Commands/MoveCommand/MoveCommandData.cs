using DG.Tweening;
using Newtonsoft.Json;
using SimpleRobots.Json;
using UnityEditor;
using UnityEngine;

namespace SimpleRobots.Commands.Data
{
    public class MoveCommandData : INodeData
    {
        public float Duration { get; set; }
        public Ease Ease { get; set; }

        [JsonProperty, JsonConverter(typeof(Vector3Converter))]
        public Vector3 TargetPosition { get; private set; }

        public void RenderData()
        {
            Duration = EditorGUILayout.FloatField("Duration", Duration);
            Ease = (Ease)EditorGUILayout.EnumPopup("Ease", Ease);
            TargetPosition = EditorGUILayout.Vector3Field("Target Position", TargetPosition);

        }
    }
}