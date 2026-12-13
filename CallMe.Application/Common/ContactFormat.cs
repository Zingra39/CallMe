using System.Text.RegularExpressions;

namespace CallMe.Application.Common;

/// <summary>
/// Formato aceito para e-mail e telefone (casos 17 e 23 do TestCases.xlsx).
/// </summary>
public static partial class ContactFormat
{
    /// <summary>
    /// E-mail já normalizado (sem espaços nas pontas, minúsculo):
    /// - antes do @: letras sem acento, números e . _ % + -
    /// - depois do @: partes com letras, números e hífen, separadas por ponto, terminando em ao menos 2 letras
    ///   (aceita "empresa.com.br").
    /// Recusa vírgula, ?, ç, acentos, espaços no meio e mais de um @.
    /// </summary>
    [GeneratedRegex(@"^[a-z0-9._%+-]+@[a-z0-9-]+(\.[a-z0-9-]+)*\.[a-z]{2,}$")]
    private static partial Regex EmailPattern();

    /// <summary>Telefone: só dígitos e os caracteres de máscara (espaço, parênteses, hífen, + e ponto).</summary>
    [GeneratedRegex(@"^[0-9\s()+.-]*$")]
    private static partial Regex PhonePattern();

    public static bool IsValidEmail(string? value) => EmailPattern().IsMatch(Normalization.Email(value));

    public static bool HasOnlyPhoneCharacters(string? value) => PhonePattern().IsMatch(value ?? string.Empty);
}
