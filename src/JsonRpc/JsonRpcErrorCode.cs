namespace Delta.JsonRpc
{

    /// <summary>
    /// Represents a highly optimized, zero-allocation readonly record struct for standard JSON-RPC 2.0 error codes.
    /// Employs implicit conversion operators to seamlessly interface with native <see cref="int"/> operations.
    /// </summary>
    /// <param name="Value">The raw numeric error code value compliant with the specification.</param>
    public readonly record struct JsonRpcErrorCode(Int32 Value)
    {

        /// <summary>
        /// The JSON sent is not a valid Request object.
        /// </summary>
        public static readonly JsonRpcErrorCode INVALID_REQUEST = new(-32600);

        /// <summary>
        /// The method does not exist / is not available on the target node.
        /// </summary>
        public static readonly JsonRpcErrorCode METHOD_NOT_FOUND = new(-32601);

        /// <summary>
        /// Invalid method parameter(s) specified during invocation.
        /// </summary>
        public static readonly JsonRpcErrorCode INVALID_PARAMS = new(-32602);

        /// <summary>
        /// Internal JSON-RPC runtime error encountered on the server side.
        /// </summary>
        public static readonly JsonRpcErrorCode INTERNAL_ERROR = new(-32603);

        /// <summary>
        /// Invalid JSON was received by the server. An error occurred on the server while parsing the JSON text.
        /// </summary>
        public static readonly JsonRpcErrorCode PARSE_ERROR = new(-32700);

         /// <summary>
        /// Implicitly converts a <see cref="JsonRpcErrorCode"/> instance directly into a native <see cref="int"/>.
        /// Prevents structural unboxing penalties during evaluation layers.
        /// </summary>
        /// <param name="code">The error code structure to convert.</param>
        public static implicit operator Int32(JsonRpcErrorCode code) => code.Value;

        /// <summary>
        /// Implicitly converts a native <see cref="Int32"/> value into a type-safe <see cref="JsonRpcErrorCode"/> structure.
        /// Vital for direct hardware stream deserialization vectors.
        /// </summary>
        /// <param name="value">The raw numeric integer value.</param>
        public static implicit operator JsonRpcErrorCode(Int32 value) => new(value);

        /// <summary>
        /// Converts the current error code value into its standard string representation.
        /// </summary>
        /// <returns>A string containing the numeric error representation for logger pipelines.</returns>
        public override String ToString() => Value.ToString();

    }

}