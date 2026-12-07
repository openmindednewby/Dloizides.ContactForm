namespace ContactForm.Tests;

public sealed class ConfirmationEmailTests
{
    [Fact]
    public void Build_WithEnabledProfile_AddressesVisitorFromSiteSenderAndRepliesToSiteRecipient()
    {
        var profile = ConfirmationProfiles.Enabled();
        profile.Recipient = "sales@example.com";
        profile.Confirmation.FromAddress = "no-reply@example.com";
        profile.Confirmation.FromName = "My Company";
        profile.Confirmation.Subject = "We have received your message";
        profile.Confirmation.Greeting = "Dear {FirstName},";
        profile.Confirmation.Body = "Thank you for contacting us.";
        var request = ConfirmationProfiles.Request("Ada Lovelace");
        request.Email = " visitor@example.com ";

        var email = ConfirmationEmail.Build(request, profile, "noreply@default.example");

        Assert.Equal("visitor@example.com", email.To.Address);
        Assert.Equal("no-reply@example.com", email.FromAddress);
        Assert.Equal("My Company", email.FromName);
        Assert.Equal("sales@example.com", email.ReplyTo);
        Assert.Equal("We have received your message", email.Subject);
        Assert.Equal("Dear Ada,\n\nThank you for contacting us.\n", email.PlainTextBody);
    }

    [Fact]
    public void Build_WithVisitorMessageCompanyAndTime_CarriesNoneOfThem()
    {
        var request = ConfirmationProfiles.Request("Ada Lovelace");
        request.Company = "Visitor Company Ltd";
        request.Message = "Buy cheap pills at http://spam.example now";
        request.TimeOfDay = "Morning http://spam.example";

        var email = ConfirmationEmail.Build(request, ConfirmationProfiles.Enabled(), "noreply@default.example");

        var bodies = email.PlainTextBody + email.HtmlBody + email.Subject;
        Assert.DoesNotContain("spam.example", bodies, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Visitor Company Ltd", bodies, StringComparison.Ordinal);
        Assert.DoesNotContain("Lovelace", bodies, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("http://spam.example/buy")]
    [InlineData("<b>Ada</b>")]
    [InlineData("Adaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    public void Build_WithNameThatIsNotAPlainFirstName_UsesFallbackGreeting(string name)
    {
        var profile = ConfirmationProfiles.Enabled();
        profile.Confirmation.FallbackGreeting = "Hello,";
        var request = ConfirmationProfiles.Request(name);

        var email = ConfirmationEmail.Build(request, profile, "noreply@default.example");

        Assert.StartsWith("Hello,\n\n", email.PlainTextBody, StringComparison.Ordinal);
        Assert.DoesNotContain(name, email.HtmlBody, StringComparison.Ordinal);
    }

    [Fact]
    public void Build_WithoutSiteSender_SendsFromDefaultAddress()
    {
        var profile = ConfirmationProfiles.Enabled();
        profile.Confirmation.FromAddress = string.Empty;

        var email = ConfirmationEmail.Build(ConfirmationProfiles.Request("Ada"), profile, "noreply@default.example");

        Assert.Equal("noreply@default.example", email.FromAddress);
    }
}
