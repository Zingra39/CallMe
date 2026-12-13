namespace CallMe.Application.Common.Exceptions;

public class ConflictException(IEnumerable<string> errors) : Exception("Conflito de dados.")
{
    public IReadOnlyList<string> Errors { get; } = [.. errors];

    public ConflictException(string error) : this([error]) { }
}
