namespace CallMe.Application.Common;

public static class Normalization
{
    public static string OnlyNumbers(string? value)
        => new([.. (value ?? string.Empty).Where(char.IsDigit)]);

    public static string Email(string? value)
        => (value ?? string.Empty).Trim().ToLowerInvariant();
}
