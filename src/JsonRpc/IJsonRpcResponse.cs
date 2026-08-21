namespace Delta.JsonRpc
{
    
    using System;
    using System.Text;
    using System.Text.Json.Serialization;

    /// <summary>
    /// Defines the baseline protocol contract for JSON-RPC responses within the Delta eco-system.
    /// </summary>
    public interface IJsonRpcResponse
    {

        /// <summary>
        /// Gets the successful result payload of the RPC invocation as an untyped object.
        /// </summary>
        Object? Result { get; }

        /// <summary>
        /// Gets the protocol error details if the invocation failed. Returns null if successful.
        /// </summary>
        JsonRpcError? Error { get; }

        /// <summary>
        /// Gets the unique identifier corresponding to the matching request.
        /// </summary>
        String? Id { get; }

        //TODO
        //IJsonRpcResponse? GetFromBytes(ReadOnlySpan<Byte> utf8Bytes, JsonSerializerContext? context)

        /// <summary>
        /// Serializes the current request instance into a standard JSON string representation.
        /// </summary>
        /// <returns>A string containing the serialized JSON response.</returns>
        String GetJsonString(JsonSerializerContext? context = null);

        /// <summary>
        /// Serializes the current response instance directly into a raw byte buffer using the specified encoding.
        /// Optimized for string-less processing when utilizing standard UTF-8 streams.
        /// </summary>
        /// <param name="encoding">The character encoding to use. Defaults to UTF-8 if null.</param>
        /// <returns>A byte array containing the serialized JSON data.</returns>
        Byte[] GetJsonBuffer(Encoding? encoding = null, JsonSerializerContext? context = null);

    }

}