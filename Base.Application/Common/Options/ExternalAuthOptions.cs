namespace Base.Application.Common.Options;

public sealed class ExternalAuthOptions
{
    public GoogleOptions Google { get; init; } = new();
    public AppleOptions Apple { get; init; } = new();
}

public sealed class GoogleOptions
{
    public int ProviderId { get; init; }
    public string ClientId { get; init; } = string.Empty;
    public string ClientSecret { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
}

public sealed class AppleOptions
{
    public int ProviderId { get; init; }
    public string ClientId { get; init; } = string.Empty;
    public string KeyId { get; init; } = string.Empty;
    public string TeamId { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
}
