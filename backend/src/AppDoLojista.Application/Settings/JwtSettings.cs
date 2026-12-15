namespace AppDoLojista.Application.Settings;

public class JwtSettings
{
    public string Issuer { get; set; } = "appdolojista";
    public string Audience { get; set; } = "appdolojista";
    public string Key { get; set; } = null!;
    public int CustomerTokenDays { get; set; } = 30;
}
