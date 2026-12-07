namespace ContactForm;

public sealed class ContactSiteProfile
{
    public string Recipient { get; set; } = string.Empty;

    public string SubjectTag { get; set; } = string.Empty;

    public string SourceLine { get; set; } = string.Empty;

    public ContactConfirmation Confirmation { get; set; } = new();
}
