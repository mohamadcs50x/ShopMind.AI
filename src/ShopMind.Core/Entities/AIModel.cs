namespace ShopMind.Core.Entities;

public sealed class AIModel
{

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Provider { get; private set; } = string.Empty;
    public string Endpoint { get; private set; } = string.Empty;
    public string ModelId { get; private set; } = string.Empty;
    public string EncryptedApiKey { get; private set; } = string.Empty;
    public float DefaultTemperature { get; private set; }
    public int DefaultMaxOutputTokens { get; private set; }
    public bool IsEnabled { get; private set; }
    public bool IsDefault { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    
    private AIModel() { }

    public static AIModel Create(
        string name,
        string provider,
        string endpoint,
        string modelId,
        string encryptedApiKey,
        float defaultTemperature = 0.2f,
        int defaultMaxOutputTokens = 800,
        bool isEnabled = true,
        bool isDefault = false,
        string? notes = null)
    {
        ValidateInputs(name, provider, endpoint, modelId, defaultTemperature, defaultMaxOutputTokens);

        var now = DateTime.UtcNow;

        return new AIModel
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Provider = provider.Trim(),
            Endpoint = endpoint.Trim().TrimEnd('/'),
            ModelId = modelId.Trim(),
            EncryptedApiKey = encryptedApiKey,
            DefaultTemperature = defaultTemperature,
            DefaultMaxOutputTokens = defaultMaxOutputTokens,
            IsEnabled = isEnabled,
            IsDefault = isDefault,
            Notes = notes?.Trim(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    public void Update(
        string name,
        string provider,
        string endpoint,
        string modelId,
        float defaultTemperature,
        int defaultMaxOutputTokens,
        bool isEnabled,
        bool isDefault,
        string? notes)
    {
        ValidateInputs(name, provider, endpoint, modelId, defaultTemperature, defaultMaxOutputTokens);

        Name = name.Trim();
        Provider = provider.Trim();
        Endpoint = endpoint.Trim().TrimEnd('/');
        ModelId = modelId.Trim();
        DefaultTemperature = defaultTemperature;
        DefaultMaxOutputTokens = defaultMaxOutputTokens;
        IsEnabled = isEnabled;
        IsDefault = isDefault;
        Notes = notes?.Trim();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetEncryptedApiKey(string encryptedApiKey)
    {
        EncryptedApiKey = encryptedApiKey;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsDefault()
    {
        if (!IsEnabled)
            throw new InvalidOperationException("مدل غیرفعال نمی‌تواند به عنوان پیش‌فرض انتخاب شود.");

        IsDefault = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UnmarkAsDefault()
    {
        IsDefault = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public bool RequiresApiKey() =>
        !Provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase);

    private static void ValidateInputs(
        string name,
        string provider,
        string endpoint,
        string modelId,
        float temperature,
        int maxOutputTokens)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelId);

        if (!Uri.TryCreate(endpoint.Trim(), UriKind.Absolute, out _))
            throw new ArgumentException("فرمت آدرس Endpoint معتبر نیست.", nameof(endpoint));

        if (temperature is < 0f or > 2f)
            throw new ArgumentOutOfRangeException(nameof(temperature), "Temperature باید بین 0 و 2 باشد.");

        if (maxOutputTokens <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxOutputTokens), "حداکثر توکن خروجی باید بزرگ‌تر از صفر باشد.");
    }
}