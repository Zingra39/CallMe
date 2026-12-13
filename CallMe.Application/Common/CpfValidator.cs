namespace CallMe.Application.Common;

public static class CpfValidator
{
    public static bool IsValid(string? cpf)
    {
        var digits = Normalization.OnlyNumbers(cpf);

        if(digits.Length != 11 || digits.Distinct().Count() == 1)
            return false;

        int firstDigit = CalculateCheckDigit(digits[..9], 10);
        int secondDigit = CalculateCheckDigit(digits[..10], 11);

        return digits[9] - '0' == firstDigit && digits[10] - '0' == secondDigit;
    }

    private static int CalculateCheckDigit(string digits, int length)
    {
        var sum = 0;
        for (var i = 0; i < digits.Length; i++)
            sum += (digits[i] - '0') * (length - i);

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
