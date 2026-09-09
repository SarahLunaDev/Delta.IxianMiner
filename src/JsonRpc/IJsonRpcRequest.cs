namespace Delta.JsonRpc
{

    using System;
    using System.Text;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Defines the baseline contract for high-performance JSON-RPC requests within the Delta eco-system.
    /// </summary>
    public interface IJsonRpcRequest
    {

        /// <summary>
        /// Gets or sets the name of the RPC method to be invoked.
        /// </summary>
        String Method { get; set; }

        /// <summary>
        /// Gets or sets the parameters for the RPC method as a key-value dictionary.
        /// </summary>
        Dictionary<String, String>? Parameters { get; set; }

        /// <summary>
        /// Gets or sets the unique request identifier used to correlate the response.
        /// </summary>
        String? Id { get; set; }
        
        /// <summary>
        /// Serializes the current request instance into a standard JSON string representation.
        /// </summary>
        /// <returns>A string containing the serialized JSON payload.</returns>
        String GetJsonString(JsonSerializerContext? context = null);

        /// <summary>
        /// Serializes the current request instance directly into a raw byte buffer using the specified encoding.
        /// Optimized for string-less processing when utilizing standard UTF-8.
        /// </summary>
        /// <param name="encoding">The character encoding to use. Defaults to UTF-8 if null.</param>
        /// <returns>A byte array containing the serialized JSON data.</returns>
        Byte[] GetJsonBuffer(Encoding? encoding = null, JsonSerializerContext? context = null);
        

        String ParametersToQueryString(Boolean urlEncode = true);
        
    }

}