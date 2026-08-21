namespace Delta.JsonRpc.Ixian
{

    using System.Text.Json;
    using System.Text.Json.Serialization;

    class UInt64Converter : JsonConverter<UInt64>
    {
        
        public override UInt64 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // FALL 2: Das JSON entspricht der offiziellen Dokumentation (normaler String)
            if (reader.TokenType == JsonTokenType.String)
            {
                return Convert.ToUInt64(reader.GetString());
            }
            return reader.GetUInt64();
        }

        public override void Write(Utf8JsonWriter writer, UInt64 value, JsonSerializerOptions options)
        {
            // Schreibt den String-Wert direkt allocationsfrei in den UTF-8 Netzwerk-Stream
            writer.WriteNumberValue(value);
        }

    }

}