namespace Delta.JsonRpc.Ixian
{

    using System.Text.Json.Serialization;

    public class SigningChallenge
    {

        [JsonPropertyName("Item1")]
        public Byte[]? Challenge { get; set; }

        [JsonPropertyName("Item2")]
        public IxiNumber MinimalDifficulty { get; set; } = new IxiNumber();

        [JsonPropertyName("Item3")]
        [JsonConverter(typeof(UInt64Converter))]
        public UInt64 BlockHeight { get; set; } = 0;
        

    }
}