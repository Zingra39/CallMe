using CallMe.Application.Common;

namespace CallMe.Tests.Application.Common;

public class NormalizationTests
{
    [Theory]
    [InlineData("529.982.247-25", "52998224725")]
    [InlineData("(11) 99999-8888", "11999998888")]
    [InlineData("01310-100", "01310100")]
    [InlineData("11999abc9999", "119999999")] // letras são descartadas
    [InlineData("", "")]
    [InlineData(null, "")]
    public void OnlyNumbers_RemovesEverythingThatIsNotADigit(string? value, string expected)
    {
        // Arrange (dados no InlineData)

        // Act
        var result = Normalization.OnlyNumbers(value);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(" Teste@Home.COM ", "teste@home.com")]
    [InlineData("teste@home.com", "teste@home.com")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void Email_TrimsAndLowercases(string? value, string expected)
    {
        // Arrange (dados no InlineData)

        // Act
        var result = Normalization.Email(value);

        // Assert
        Assert.Equal(expected, result);
    }
}
