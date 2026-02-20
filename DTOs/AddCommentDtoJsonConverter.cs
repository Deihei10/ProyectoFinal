using System.Text.Json;
using System.Text.Json.Serialization;

namespace Effica.Api.DTOs
{
	public class AddCommentDtoJsonConverter : JsonConverter<AddCommentDto>
	{
		public override AddCommentDto? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			if (reader.TokenType == JsonTokenType.String)
			{
				var s = reader.GetString();
				return new AddCommentDto { Texto = s ?? string.Empty };
			}

			if (reader.TokenType != JsonTokenType.StartObject)
				throw new JsonException("Se esperaba un objeto JSON o un string.");

			string? texto = null;

			while (reader.Read())
			{
				if (reader.TokenType == JsonTokenType.EndObject)
					break;

				if (reader.TokenType != JsonTokenType.PropertyName)
					continue;

				var prop = reader.GetString() ?? "";
				reader.Read();

				if (prop.Equals("texto", StringComparison.OrdinalIgnoreCase))
				{
					texto = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
				}
				else
				{
					if (reader.TokenType == JsonTokenType.StartObject || reader.TokenType == JsonTokenType.StartArray)
					{
						reader.Skip();
					}
				}
			}

			return new AddCommentDto { Texto = texto ?? string.Empty };
		}

		public override void Write(Utf8JsonWriter writer, AddCommentDto value, JsonSerializerOptions options)
		{
			writer.WriteStartObject();
			writer.WriteString("texto", value.Texto ?? "");
			writer.WriteEndObject();
		}
	}
}