namespace ContactForm.Tests;

internal static class ConfirmationProfiles
{
    public static ContactSiteProfile Enabled() => new()
    {
        Recipient = "sales@example.com",
        SubjectTag = "My site",
        SourceLine = "Sent from the contact form.",
        Confirmation = new ContactConfirmation
        {
            Enabled = true,
            FromAddress = "no-reply@example.com",
            FromName = "My Company",
            Subject = "We have received your message",
            Greeting = "Dear {FirstName},",
            FallbackGreeting = "Hello,",
            Body = "Thank you for contacting us. We will reply within one working day.",
        },
    };

    public static SubmitContactFormRequest Request(string name) => new()
    {
        SiteId = "mysite",
        Name = name,
        Email = " visitor@example.com ",
        Company = "Visitor Company Ltd",
        Message = "Buy cheap pills at http://spam.example now",
        TimeOfDay = "Morning http://spam.example",
    };
}
