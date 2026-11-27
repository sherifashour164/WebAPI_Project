namespace WebAPI_Project.Results
{
    /// <summary>
    /// Represents an operation result that also carries a value when it succeeds.
    /// </summary>
    /// <typeparam name="T">The type of the value returned on success.</typeparam>
    public class GenericResult<T> : Result
    {
        /// <summary>Gets the operation's value, or the default for <typeparamref name="T"/> on failure.</summary>
        public T? Value { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericResult{T}"/> class.
        /// </summary>
        /// <param name="isSuccess">Whether the operation succeeded.</param>
        /// <param name="value">The value to carry.</param>
        /// <param name="error">The error message, or an empty string on success.</param>
        protected GenericResult(bool isSuccess, T? value, string error) : base(isSuccess, error)
            => Value = value;

        /// <summary>Creates a successful result carrying <paramref name="value"/>.</summary>
        /// <param name="value">The value to carry.</param>
        /// <returns>A successful result.</returns>
        public static GenericResult<T> Success(T value)
            => new GenericResult<T>(true, value, string.Empty);

        /// <summary>Creates a failed result.</summary>
        /// <param name="error">The error message.</param>
        /// <returns>A failed result.</returns>
        public static new GenericResult<T> Failure(string error)
            => new GenericResult<T>(false, default, error);
    }
}
