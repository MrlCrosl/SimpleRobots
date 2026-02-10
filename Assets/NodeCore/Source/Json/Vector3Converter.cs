using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SimpleRobots.Json
{
    public class Vector3Converter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Vector3);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
            JsonSerializer serializer)
        {
            try
            {
                JObject jsonObject = JObject.Load(reader);
                float x = jsonObject["x"].Value<float>();
                float y = jsonObject["y"].Value<float>();
                float z = jsonObject["z"].Value<float>();
                return new Vector3(x, y, z);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to parse Vector3 {objectType} : {ex.Message}");
                return null;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            Vector3 vector = (Vector3)value;
            JObject jsonObject = new JObject
            {
                { "x", vector.x },
                { "y", vector.y },
                { "z", vector.z }
            };
            jsonObject.WriteTo(writer);
        }
    }
}