namespace GreenCarWash.Validators
{
    /// <summary>
    /// Holds the result of a schema validation — IsValid flag and list of error messages.
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid => !Errors.Any();
        public List<string> Errors { get; } = new();
    }
}
