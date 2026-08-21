namespace Delta.JsonRpc
{
    using System;
    using System.Text;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System.Text.Json.Serialization.Metadata;

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonSerializable(typeof(JsonRpcRequest))]
    [JsonSerializable(typeof(JsonRpcError))]
    public partial class JsonRpcSerializerContext : JsonSerializerContext
    {
    }

    /// <summary>
    /// Represents a default, untyped JSON-RPC response envelope. 
    /// Inherits from the generic counterpart mapping the execution payload as a standard fallback object.
    /// </summary>
    public class JsonRpcResponse : JsonRpcResponse<Object>
    {
        
        /// <summary>
        /// Initializes a new, empty instance of the <see cref="JsonRpcResponse"/> class for default serialization frameworks.
        /// </summary>
        public JsonRpcResponse() : base() { }

        /// <summary>
        /// Initializes a successful instance of the <see cref="JsonRpcResponse"/> class with a generic result payload.
        /// </summary>
        /// <param name="result">The payload data to return to the caller.</param>
        /// <param name="id">The optional unique identifier for request correlation.</param>
        public JsonRpcResponse(Object? result, String? id = null) : base(result, null, id) { }

        /// <summary>
        /// Initializes a failed instance of the <see cref="JsonRpcResponse"/> class with a pre-constructed protocol error object.
        /// </summary>
        /// <param name="error">The structured protocol exception data.</param>
        /// <param name="id">The optional unique identifier for request correlation.</param>
        public JsonRpcResponse(JsonRpcError? error, String? id = null) : base(null, error, id) { }

        /// <summary>
        /// Initializes a failed instance of the <see cref="JsonRpcResponse"/> class by passing discrete numeric error states and descriptions.
        /// </summary>
        /// <param name="code">The specific error classification code.</param>
        /// <param name="message">The descriptive human-readable failure string.</param>
        /// <param name="id">The optional unique identifier for request correlation.</param>
        public JsonRpcResponse(Int32 code, String message, String? id = null) : base(null, new JsonRpcError(code, message), id) { }
        
    }

    /// <summary>
    /// Represents a highly optimized, generic JSON-RPC response envelope designed for direct processing via unmanaged memory blocks.
    /// </summary>
    /// <typeparam name="TResult">The type-safe structure of the expected successful execution payload.</typeparam>
    public class JsonRpcResponse<TResult> : IJsonRpcResponse
    {   

        /// <summary>
        /// Gets or sets the successful result payload of the RPC invocation. 
        /// </summary>
        [JsonPropertyName("result")]
        [JsonPropertyOrder(1)]
        public TResult? Result { get; set; } = default;

        /// <summary>
        /// Explicit implementation mapping the generic execution result back to an untyped object interface vector.
        /// </summary>
        Object? IJsonRpcResponse.Result => this.Result;
        
        /// <summary>
        /// Gets or sets the error object details if the RPC invocation failed. Returns null on success.
        /// </summary>
        [JsonPropertyName("error")]
        [JsonPropertyOrder(2)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public JsonRpcError? Error { get; set; } = null;

        /// <summary>
        /// Gets or sets the unique identifier corresponding to the matching request payload.
        /// </summary>
        [JsonPropertyName("id")]
        [JsonPropertyOrder(3)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public String? Id { get; set; } = null;

        /// <summary>
        /// Initializes a new, empty instance of the <see cref="JsonRpcResponse{TResult}"/> class for the default deserializer factory.
        /// </summary>
        public JsonRpcResponse() { }

        /// <summary>
        /// Initializes a full instance of the <see cref="JsonRpcResponse{TResult}"/> class with all structural variables specified.
        /// </summary>
        /// <param name="result">The type-safe success payload structure.</param>
        /// <param name="error">The structured protocol error details model.</param>
        /// <param name="id">The unique request correlation token.</param>
        public JsonRpcResponse(TResult? result = default, JsonRpcError? error = null, String? id = null)
        {
            this.Result = result;
            this.Error = error;
            this.Id = id;
        }

        /// <summary>
        /// Initializes a successful instance of the <see cref="JsonRpcResponse{TResult}"/> class with a type-safe result.
        /// </summary>
        /// <param name="result">The type-safe success payload structure.</param>
        /// <param name="id">The unique request correlation token.</param>
        public JsonRpcResponse(TResult? result, String? id = null) : this(result, null, id) { }

        /// <summary>
        /// Initializes a failed instance of the <see cref="JsonRpcResponse{TResult}"/> class with a pre-constructed protocol error.
        /// </summary>
        /// <param name="error">The structured protocol error details model.</param>
        /// <param name="id">The unique request correlation token.</param>
        public JsonRpcResponse(JsonRpcError? error, String? id = null) : this(default, error, id) { }

        /// <summary>
        /// Initializes a failed instance of the <see cref="JsonRpcResponse{TResult}"/> class by specifying raw numeric codes and error contexts.
        /// </summary>
        /// <param name="code">The specific numeric error code.</param>
        /// <param name="message">The descriptive human-readable failure string.</param>
        /// <param name="id">The unique request correlation token.</param>
        public JsonRpcResponse(Int32 code, String message, String? id = null) : this(default, new JsonRpcError(code, message), id) { }

        /// <summary>
        /// Deserializes a generic JSON-RPC response envelope at hardware-accelerated speeds directly from an unmanaged memory block.
        /// </summary>
        /// <param name="utf8Bytes">The raw UTF-8 encoded byte span extracted from a network or streaming socket socket.</param>
        /// <returns>A fully hydrated <see cref="JsonRpcResponse{TResult}"/> context package.</returns>
        /// <exception cref="ArgumentException">Thrown when the inbound memory buffer span is completely empty.</exception>
        public static JsonRpcResponse<TResult>? GetFromBytes(ReadOnlySpan<Byte> utf8Bytes, JsonSerializerContext? context = null)
        {
            if (utf8Bytes.IsEmpty) throw new ArgumentException("Buffer can't be empty.", nameof(utf8Bytes));

            if(context != null) {
                return JsonSerializer.Deserialize(utf8Bytes, (JsonTypeInfo<JsonRpcResponse<TResult>>)context.GetTypeInfo(typeof(JsonRpcResponse<TResult>))!);
            }
            return JsonSerializer.Deserialize<JsonRpcResponse<TResult>>(utf8Bytes);
        }

        public static JsonRpcResponse<TResult>? GetFromStream(Stream utf8Stream, JsonSerializerContext? context = null)
        {
            if (utf8Stream == null) throw new ArgumentNullException(nameof(utf8Stream));

            if (context != null) 
            {
                var typeInfo = (JsonTypeInfo<JsonRpcResponse<TResult>>)context.GetTypeInfo(typeof(JsonRpcResponse<TResult>))!;
                return JsonSerializer.Deserialize(utf8Stream, typeInfo);
            }
            
            return JsonSerializer.Deserialize<JsonRpcResponse<TResult>>(utf8Stream);
        }

        /// <summary>
        /// Serializes the current response context layer into a baseline JSON string representation.
        /// </summary>
        /// <returns>A standard text string containing the JSON structure payload.</returns>
        public String GetJsonString(JsonSerializerContext? context = null)
        {
            if(context != null) {
                return JsonSerializer.Serialize(this, (JsonTypeInfo<JsonRpcResponse<TResult>>)context.GetTypeInfo(typeof(JsonRpcResponse<TResult>))!);
            }
            return JsonSerializer.Serialize(this);
        }

        /// <summary>
        /// Serializes the current response envelope directly into a raw byte buffer using the specified encoding.
        /// Enforces high-speed UTF-8 serialization by routing directly to the runtime hardware-optimized byte pipeline if no custom encoding is provided.
        /// </summary>
        /// <param name="encoding">The character encoding to use. Defaults to UTF-8 if null.</param>
        /// <returns>A hardware-optimized byte array containing the serialized JSON response data.</returns>
        public Byte[] GetJsonBuffer(Encoding? encoding = null, JsonSerializerContext? context = null)
        {
            // 1. Wenn ein fremdes Encoding (z.B. ASCII / UTF-16) verlangt wird:
            if (encoding != null && !encoding.Equals(Encoding.UTF8))
            {
                return encoding.GetBytes(this.GetJsonString(context));
            }

            // 2. High-Speed UTF-8 Pfad MIT Source Generation (Zero String Allocation)
            if (context != null)
            {
                var typeInfo = (JsonTypeInfo<JsonRpcResponse<TResult>>)context.GetTypeInfo(typeof(JsonRpcResponse<TResult>))!;
                return JsonSerializer.SerializeToUtf8Bytes(this, typeInfo);
            }
            
            // 3. Fallback: UTF-8 Pfad mit Reflection
            return JsonSerializer.SerializeToUtf8Bytes(this);
        }

    }

}