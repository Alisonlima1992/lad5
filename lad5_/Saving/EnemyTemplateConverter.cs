using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class EnemyTemplateConverter : JsonConverter<CEnemyTemplate>
    {
        private const string TypeField = "$type";

        public override CEnemyTemplate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using JsonDocument jsonDoc = JsonDocument.ParseValue(ref reader);
            JsonElement root = jsonDoc.RootElement;
            string raw = root.GetRawText();

            if (!root.TryGetProperty(TypeField, out JsonElement typeElement))
                return Deserialize<CNormalEnemyTemplate>(raw, options);

            string? type = typeElement.GetString();
            switch (type)
            {
                case nameof(CNormalEnemyTemplate):
                    return Deserialize<CNormalEnemyTemplate>(raw, options);
                case nameof(CArmoredEnemyTemplate):
                    return Deserialize<CArmoredEnemyTemplate>(raw, options);
                case nameof(CHealingEnemyTemplate):
                    return Deserialize<CHealingEnemyTemplate>(raw, options);
                default:
                    throw new NotSupportedException($"Неизвестный тип противника: {type}");
            }
        }

        private static T Deserialize<T>(string raw, JsonSerializerOptions options) where T : CEnemyTemplate
        {
            return JsonSerializer.Deserialize<T>(raw, options)
                ?? throw new JsonException("Пустой объект противника.");
        }

        public override void Write(Utf8JsonWriter writer, CEnemyTemplate value, JsonSerializerOptions options)
        {
            string json = JsonSerializer.Serialize(value, value.GetType(), options);
            using JsonDocument jsonDoc = JsonDocument.Parse(json);

            writer.WriteStartObject();
            writer.WriteString(TypeField, value.GetType().Name);
            foreach (JsonProperty property in jsonDoc.RootElement.EnumerateObject())
                property.WriteTo(writer);
            writer.WriteEndObject();
        }
    }
}
