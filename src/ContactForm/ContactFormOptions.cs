namespace ContactForm;

public sealed class ContactFormOptions
{
    public const string SectionName = "ContactForm";

    public string Recipient { get; set; } = "hello@dloizides.com";

    public IDictionary<string, ContactSiteProfile> Sites { get; set; } =
        new Dictionary<string, ContactSiteProfile>(StringComparer.OrdinalIgnoreCase);
}
