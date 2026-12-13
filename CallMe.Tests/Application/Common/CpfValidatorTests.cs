using CallMe.Application.Common;

namespace CallMe.Tests.Application.Common;

public class CpfValidatorTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("11144477735")]
    [InlineData("529.982.247-25")] // máscara é ignorada
    public void IsValid_ValidCpf_ReturnsTrue(string cpf)
    {
        // Arrange (dados no InlineData)

        // Act
        var result = CpfValidator.IsValid(cpf);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("11111111111")] // todos os dígitos iguais
    [InlineData("00000000000")]
    [InlineData("52998224724")] // segundo dígito verificador errado
    [InlineData("52998224715")] // primeiro dígito verificador errado
    [InlineData("5299822472")]  // 10 dígitos
    [InlineData("529982247250")] // 12 dígitos
    [InlineData("")]
    [InlineData(null)]
    public void IsValid_InvalidCpf_ReturnsFalse(string? cpf)
    {
        // Arrange (dados no InlineData)

        // Act
        var result = CpfValidator.IsValid(cpf);

        // Assert
        Assert.False(result);
    }
}
