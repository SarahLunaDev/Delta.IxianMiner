namespace Delta.JsonRpc
{

    using System;
    using System.Net;

    using System.Text;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using System.Text.Json.Serialization.Metadata;

    /// <summary>
    /// Represents a highly optimized, lightweight JSON-RPC request tailored for .NET 11.
    /// Supports multi-protocol instantiation via byte spans, key-value dictionaries, or HTTP URL query strings.
    /// </summary>
    public class JsonRpcRequest : IJsonRpcRequest
    {
        
        /// <summary>
        /// Gets or sets the name of the RPC method to be invoked.
        /// </summary>
        [JsonPropertyName("method")]
        [JsonPropertyOrder(1)]
        public String Method { get; set; } = "unknow";

        /// <summary>
        /// Gets or sets the parameters for the RPC method as a key-value dictionary.
        /// </summary>
        [JsonPropertyName("params")]
        [JsonPropertyOrder(2)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<String, String>? Parameters { get; set; } = null;

        /// <summary>
        /// Gets or sets the unique request identifier used to correlate the response.
        /// Can be an integer or a string. For notifications, this value is null.
        /// </summary>
        [JsonPropertyName("id")]
        [JsonPropertyOrder(3)]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public String? Id { get; set; } = null;

        /// <summary>
        /// Initializes a new, empty instance of the <see cref="JsonRpcRequest"/> class for default deserialization.
        /// </summary>
        public JsonRpcRequest() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonRpcRequest"/> class using a pre-allocated parameter dictionary.
        /// </summary>
        /// <param name="method">The name of the RPC method to invoke.</param>
        /// <param name="parameters">An optional dictionary containing the method parameters.</param>
        /// <param name="id">The optional unique identifier for the request correlation.</param>
        public JsonRpcRequest(String method, Dictionary<String, String>? parameters = null, String? id = null)
        {
            this.Method = method;
            if (parameters != null)
            {
                this.Parameters = parameters;
            }
            this.Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JsonRpcRequest"/> class by automatically parsing an HTTP URL query string.
        /// </summary>
        /// <param name="method">The name of the RPC method, typically extracted from the HTTP request path.</param>
        /// <param name="parameters">The raw URL query string (e.g., "?key1=value1&amp;key2=value2") to be decomposed.</param>
        /// <param name="id">The optional unique identifier for the request.</param>
        public JsonRpcRequest(String method, String? parameters, String? id = null)
        {
            this.Method = method;
            this.Parameters = new Dictionary<String, String>();
            if (parameters != null && parameters.Length >= 1)
            {
                if (parameters[0] == '?')
                {
                    parameters = parameters.Substring(1);
                }
                foreach (string parameter in parameters.Split("&", StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] kv = parameter.Split("=", 2, StringSplitOptions.None);
                    if (this.Parameters.ContainsKey(kv[0]))
                    {
                        this.Parameters.Add(kv[0], kv.Length == 2 ? kv[1] : "true");
                    }
                    else
                    {
                        this.Parameters[kv[0]] = kv.Length == 2 ? kv[1] : "true";
                    }
                }
            }
            this.Id = id;
        }


        /// <summary>
        /// Deserializes a JSON-RPC request at hardware-accelerated speeds directly from an unmanaged memory block.
        /// </summary>
        /// <param name="data">The raw UTF-8 encoded byte span extracted from a network or socket stream.</param>
        /// <returns>A fully hydrated <see cref="JsonRpcRequest"/> instance, or null if the provided span is empty.</returns>
        public static JsonRpcRequest? GetFromJsonBytes(ReadOnlySpan<Byte> data, JsonSerializerContext? context = null)
        {
            if (data.IsEmpty) return null;
            if(context != null) {
                return JsonSerializer.Deserialize(data, (JsonTypeInfo<JsonRpcRequest>)context.GetTypeInfo(typeof(JsonRpcRequest))!);
            }
            return JsonSerializer.Deserialize<JsonRpcRequest>(data);
        }
        
        /// <summary>
        /// Serializes the current request instance into a standard JSON string representation.
        /// </summary>
        /// <returns>A string containing the serialized JSON payload.</returns>
        public String GetJsonString(JsonSerializerContext? context = null)
        {
            if(context != null) {
                return JsonSerializer.Serialize(this, (JsonTypeInfo<JsonRpcRequest>)context.GetTypeInfo(typeof(JsonRpcRequest))!);
            }
            return JsonSerializer.Serialize(this);
        }

        /// <summary>
        /// Serializes the current request instance directly into a raw byte buffer using the specified encoding.
        /// Enforces high-speed UTF-8 serialization by routing directly to the runtime hardware-optimized byte pipeline if no custom encoding is provided.
        /// </summary>
        /// <param name="encoding">The character encoding to use. Defaults to UTF-8 if null.</param>
        /// <returns>A hardware-optimized byte array containing the serialized JSON data.</returns>
        public Byte[] GetJsonBuffer(Encoding? encoding = null, JsonSerializerContext? context = null)
        {
            // 1. Wenn ein fremdes Encoding verlangt wird:
            if (encoding != null && !encoding.Equals(Encoding.UTF8))
            {
                return encoding.GetBytes(this.GetJsonString(context));
            }

            // 2. High-Speed UTF-8 Pfad MIT Source Generation (Zero String Allocation)
            if (context != null)
            {
                var typeInfo = (JsonTypeInfo<JsonRpcRequest>)context.GetTypeInfo(typeof(JsonRpcRequest))!;
                return JsonSerializer.SerializeToUtf8Bytes(this, typeInfo);
            }
            
            // 3. Fallback: UTF-8 Pfad mit Reflection
            return JsonSerializer.SerializeToUtf8Bytes(this);
        }

        public String ParametersToQueryString(Boolean urlEncode = true)
        {
            String result = "";
            if(this.Parameters != null && this.Parameters.Count > 0)
            {
                Int32 i = 0;
                foreach(String key in this.Parameters.Keys)
                {
                    result += ((i != 0) ? "&" : "") + key + "=" + WebUtility.UrlEncode(this.Parameters[key]);
                    i++;
                }
            }
            return result;
        }

    }

}