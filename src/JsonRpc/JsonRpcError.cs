namespace Delta.JsonRpc
{

    using System.Text.Json;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Encapsulates protocol-compliant error data context when a JSON-RPC invocation fails.
    /// Employs precise serialization ordering to optimize network buffer stream reads.
    /// </summary>
    public class JsonRpcError
    {
        
        /// <summary>
        /// Gets or sets the numeric error code indicating the definitive protocol failure vector.
        /// </summary>
        [JsonPropertyName("code")]
        [JsonPropertyOrder(1)]
        public Int32 Code { get; set; } = 0;

        /// <summary>
        /// Gets or sets the verbose human-readable error description context.
        /// </summary>
        [JsonPropertyName("message")]
        [JsonPropertyOrder(2)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public String? Message { get; set; } = null;

        /// <summary>
        /// Gets or sets the optional primitive or structured contextual error data payload.
        /// Automatically omitted during stream serialization if null to maximize bandwidth hygiene.
        /// </summary>
        [JsonPropertyName("data")]
        [JsonPropertyOrder(3)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public JsonElement? Data { get; set; } = null;

        /// <summary>
        /// Initializes a new, empty instance of the <see cref="JsonRpcError"/> class for baseline infrastructure factory generation.
        /// </summary>
        public JsonRpcError() { }

        /// <summary>
        /// Initializes a full instance of the <see cref="JsonRpcError"/> contract with explicit failure parameters.
        /// </summary>
        /// <param name="code">The deterministic numeric error classification code.</param>
        /// <param name="message">The optional short descriptive human-readable failure context string.</param>
        /// <param name="data">The optional structural <see cref="JsonElement"/> metadata packet.</param>
        public JsonRpcError(Int32 code, String? message = null, JsonElement? data = null)
        {
            this.Code = code;
            this.Message = message;
            this.Data = data;
        }

     }

}