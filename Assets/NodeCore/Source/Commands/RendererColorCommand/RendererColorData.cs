 using DG.Tweening;
    using Newtonsoft.Json;
    using SimpleRobots.Json;
    using UnityEditor;
    using UnityEngine;

    namespace SimpleRobots.Commands.Data
    {
        public class RendererColorData : INodeData
        {
            public float Duration { get; set; }
            public Ease Ease { get; set; }

            [JsonProperty, JsonConverter(typeof(ColorConverter))]
            public Color TargetColor { get; private set; }

            public void RenderData()
            {
                Duration = EditorGUILayout.FloatField("Duration", Duration);
                Ease = (Ease)EditorGUILayout.EnumPopup("Ease", Ease);
                TargetColor = EditorGUILayout.ColorField("TargetColor", TargetColor);

            }
        }
    }