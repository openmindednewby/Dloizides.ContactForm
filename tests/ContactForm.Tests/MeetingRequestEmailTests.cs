namespace ContactForm.Tests;

public sealed class MeetingRequestEmailTests
{
    [Fact]
    public void Build_WithSiteProfile_AddressesSiteRecipientAndRepliesToVisitor()
    {
        var request = new SubmitContactFormRequest
        {
            Name = " Ada Lovelace ",
            Email = " ada@example.com ",
            Message = "Please call me about a demo.",
            PreferredDay = new DateOnly(2027, 1, 4),
            TimeOfDay = "Morning",
        };
        var profile = new ContactSiteProfile
        {
            Recipient = "sales@example.com",
            SubjectTag = "FinReg website",
            SourceLine = "Sent from the contact form.",
        };

        var email = MeetingRequestEmail.Build(request, profile, "noreply@example.com");

        Assert.Equal("sales@example.com", email.To.Address);
        Assert.Equal("noreply@example.com", email.FromAddress);
        Assert.Equal("ada@example.com", email.ReplyTo);
        Assert.Equal("[FinReg website] Meeting request: Ada Lovelace, Mon 4 Jan 2027", email.Subject);
        Assert.Contains("Time of day: Morning", email.PlainTextBody, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_WithHtmlInMessage_EncodesTheHtmlBody()
    {
        var request = new SubmitContactFormRequest
        {
            Name = "Ada",
            Email = "ada@example.com",
            Message = "<script>alert(1)</script>",
        };
        var profile = new ContactSiteProfile { Recipient = "sales@example.com", SubjectTag = "Site", SourceLine = "Form" };

        var email = MeetingRequestEmail.Build(request, profile, "noreply@example.com");

        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", email.HtmlBody, StringComparison.Ordinal);
        Assert.Equal("[Site] Meeting request: Ada", email.Subject);
    }
}
