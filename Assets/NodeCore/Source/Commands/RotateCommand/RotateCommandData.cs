using DG.Tweening;
using Newtonsoft.Json;
using SimpleRobots.Json;
using UnityEditor;
using UnityEngine;

namespace SimpleRobots.Commands.Data
{
    public class RotateCommandData : INodeData
    {
        public float Duration { get; set; }
        public Ease Ease { get; set; }

        [JsonProperty] public RotateMode RotateMode { get; private set; }

        [JsonProperty, JsonConverter(typeof(Vector3Converter))]
        public Vector3 TargetRotation { get; private set; }


        public void RenderData()
        {
            Duration = EditorGUILayout.FloatField("Duration", Duration);
            Ease = (Ease)EditorGUILayout.EnumPopup("Ease", Ease);
            RotateMode = (RotateMode)EditorGUILayout.EnumPopup("Rotation Mode", RotateMode);
            TargetRotation = EditorGUILayout.Vector3Field("Target Rotation", TargetRotation);
        }
    }
}