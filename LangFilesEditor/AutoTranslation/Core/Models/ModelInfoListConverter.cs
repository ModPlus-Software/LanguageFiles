namespace LangFilesEditor.AutoTranslation.Core.Models;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Десериализует "Models" из JSON: либо массив строк ["a","b"], либо массив объектов.
/// </summary>
public class ModelInfoListConverter : JsonConverter<List<ModelInfo>>
{
    /// <inheritdoc />
    public override List<ModelInfo> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var list = new List<ModelInfo>();
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("Ожидается массив");

        reader.Read();
        while (reader.TokenType != JsonTokenType.EndArray)
        {
            if (reader.TokenType == JsonTokenType.String)
                list.Add(new ModelInfo { Name = reader.GetString() ?? "" });
            else if (reader.TokenType == JsonTokenType.StartObject)
            {
                var obj = JsonSerializer.Deserialize<ModelInfo>(ref reader, options);
                if (obj != null) list.Add(obj);
            }
            reader.Read();
        }
        return list;
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, List<ModelInfo> value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var m in value ?? [])
        {
            writer.WriteStartObject();
            writer.WriteString("Name", m.Name);
            if (m.CostPerMillionTokens.HasValue)
                writer.WriteNumber("CostPerMillionTokens", m.CostPerMillionTokens.Value);
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
    }
}
