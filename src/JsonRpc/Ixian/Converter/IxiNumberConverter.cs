


namespace Delta.JsonRpc.Ixian
{
    using System.Numerics;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    class IxiNumberConverter : JsonConverter<IxiNumber>
    {
        
        public override IxiNumber? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // Prüfen, ob der aktuelle JSON-Wert ein String ist
            if (reader.TokenType == JsonTokenType.String)
            {
                String? s = reader.GetString();
                return s != null ? new IxiNumber(s) : null;
            }

            // Falls der Node/Miner die IxiNumber unerwartet als Zahl (Number) schickt,
            // fangen wir das hier ab, um Abstürze zu verhindern (Abwärtskompatibilität)
            if (reader.TokenType == JsonTokenType.Number)
            {
                // Falls IxiNumber intern auf long/Int64 basiert:
                return new IxiNumber(reader.GetInt64());
            }

            // 3. Fehler-Workaround für den Bug in /getsigningchallenge: {"amount": ...}
            if (reader.TokenType == JsonTokenType.StartObject)
            {
                using (JsonDocument doc = JsonDocument.ParseValue(ref reader))
                {
                    // Suchen nach dem "amount" Feld aus der Ixian-API
                    if (doc.RootElement.TryGetProperty("amount", out JsonElement amountProperty))
                    {
                        // Wenn 'amount' eine Zahl oder ein valider Zahlen-String ist
                        String? rawText = amountProperty.ValueKind == JsonValueKind.String 
                            ? amountProperty.GetString() 
                            : amountProperty.GetRawText();

                        if (!String.IsNullOrEmpty(rawText) && BigInteger.TryParse(rawText, out BigInteger parsedAmount))
                        {
                            // WICHTIG: Nutzt den 'BigInteger'-Konstruktor, der den Wert 1:1 übernimmt 
                            // und NICHT nochmals mit dem Divisor multipliziert!
                            return new IxiNumber(parsedAmount);
                        }
                        
                        if (amountProperty.ValueKind == JsonValueKind.Null)
                        {
                            return null;
                        }
                    }
                    
                    throw new JsonException("IxiNumber-Objekt enthielt kein gültiges oder lesbares 'amount'-Feld.");
                }
            }

            // Falls der Wert im JSON explizit 'null' ist
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            throw new JsonException($"Unerwarteter Token '{reader.TokenType}' beim Parsen von IxiNumber.");
        }

        public override void Write(Utf8JsonWriter writer, IxiNumber? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                // Schreibt den String-Wert direkt allocationsfrei in den UTF-8 Netzwerk-Stream
                writer.WriteStringValue(value.ToString());
            }
        }

    }

}