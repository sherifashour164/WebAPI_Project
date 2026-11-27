namespace WebAPI_Project.Results
{
    /// <summary>
    /// Describes whether an operation succeeded and any associated error.
    /// </summary>
    public class Result
    {
        /// <summary>Gets whether the operation succeeded.</summary>
        public bool IsSuccess { get; }

        /// <summary>Gets whether the operation failed.</summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>Gets the error message, or an empty string when the operation succeeded.</summary>
        public string Error { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Result"/> class.
        /// </summary>
        /// <param name="isSuccess">Whether the operation succeeded.</param>
        /// <param name="error">The error message, or an empty string on success.</param>
        protected Result(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        /// <summary>Creates a successful result.</summary>
        /// <returns>A result with <see cref="IsSuccess"/> set to true.</returns>
        public static Result Success() => new Result(true, string.Empty);

        /// <summary>Creates a failed result.</summary>
        /// <param name="error">The error message.</param>
        /// <returns>A result with <see cref="IsFailure"/> set to true.</returns>
        public static Result Failure(string error) => new Result(false, error);
    }
}
