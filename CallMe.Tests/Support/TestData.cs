namespace CallMe.Tests.Support;

/// <summary>Dados usados nos testes, a maioria tirada da planilha TestCases.xlsx.</summary>
public static class TestData
{
    /// <summary>CPF com dígitos verificadores corretos.</summary>
    public const string ValidCpf = "52998224725";

    public const string ExistingName = "Gustavo Prevideli Zingra";
    public const string MissingName = "Kassio Rodrigues de Alcantara";
    public const string NameKeyword = "Souza";

    public const string ExistingEmail = "contato.ficticio.callme@gmail.com";
    public const string MissingEmail = "kassio.ronal@endevar.com.br";
    public const string EmailKeyword = "@gmail";

    public const string ExistingPhone = "11999998888";
    public const string MissingPhone = "11911112222";
}
