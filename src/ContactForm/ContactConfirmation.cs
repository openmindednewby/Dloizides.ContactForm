namespace ContactForm;

public sealed class ContactConfirmation
{
    public const string FirstNamePlaceholder = "{FirstName}";

    public bool Enabled { get; set; }

    public string FromAddress { get; set; } = string.Empty;

    public string FromName { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Greeting { get; set; } = string.Empty;

    public string FallbackGreeting { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;
}
