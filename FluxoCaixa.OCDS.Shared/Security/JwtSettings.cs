namespace FluxoCaixa.OCDS.Shared.Security;

public class JwtSettings
{
    public string Secret { get; set; } = "MyUltraSecretKey123456";
    public string Issuer { get; set; } = "FluxoCaixaAPI";
    public string Audience { get; set; } = "FluxoCaixaUsers";
    public int ExpirationMinutes { get; set; } = 60;
}
