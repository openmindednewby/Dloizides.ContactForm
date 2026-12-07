using Email.Abstractions;
using Email.Abstractions.Abstractions;
using Email.Smtp.Configuration;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ContactForm.Tests;

public sealed class SubmitContactFormConfirmationTests
{
    [Fact]
    public async Task HandleAsync_WithConfirmationEnabled_SendsConfirmationToVisitorAfterNotify()
    {
        var email = new RecordingEmailService();
        var endpoint = BuildEndpoint(email, ConfirmationProfiles.Enabled());

        await endpoint.HandleAsync(ConfirmationProfiles.Request("Ada Lovelace"), CancellationToken.None);

        Assert.Equal(2, email.Sent.Count);
        Assert.Equal("sales@example.com", email.Sent[0].To.Address);
        Assert.Equal("visitor@example.com", email.Sent[1].To.Address);
        Assert.Equal(StatusCodes.Status200OK, endpoint.HttpContext.Response.StatusCode);
    }

    [Fact]
    public async Task HandleAsync_WhenNotifyFails_SendsNoConfirmationAndReturns502()
    {
        var email = new RecordingEmailService(EmailResult.Failure("SMTP connection refused"));
        var endpoint = BuildEndpoint(email, ConfirmationProfiles.Enabled());

        await endpoint.HandleAsync(ConfirmationProfiles.Request("Ada Lovelace"), CancellationToken.None);

        Assert.Equal("sales@example.com", Assert.Single(email.Sent).To.Address);
        Assert.Equal(StatusCodes.Status502BadGateway, endpoint.HttpContext.Response.StatusCode);
    }

    [Fact]
    public async Task HandleAsync_WhenConfirmationFails_StillReturns200()
    {
        var email = new RecordingEmailService(EmailResult.Success(), EmailResult.Failure("mailbox unavailable"));
        var endpoint = BuildEndpoint(email, ConfirmationProfiles.Enabled());

        await endpoint.HandleAsync(ConfirmationProfiles.Request("Ada Lovelace"), CancellationToken.None);

        Assert.Equal(2, email.Sent.Count);
        Assert.Equal(StatusCodes.Status200OK, endpoint.HttpContext.Response.StatusCode);
    }

    [Fact]
    public async Task HandleAsync_WithConfirmationDisabled_SendsOnlyTheNotify()
    {
        var email = new RecordingEmailService();
        var profile = ConfirmationProfiles.Enabled();
        profile.Confirmation.Enabled = false;
        var endpoint = BuildEndpoint(email, profile);

        await endpoint.HandleAsync(ConfirmationProfiles.Request("Ada Lovelace"), CancellationToken.None);

        Assert.Equal("sales@example.com", Assert.Single(email.Sent).To.Address);
    }

    [Fact]
    public async Task HandleAsync_WithoutConfirmationFromAddress_SendsConfirmationFromSmtpFromAddress()
    {
        var email = new RecordingEmailService();
        var profile = ConfirmationProfiles.Enabled();
        profile.Confirmation.FromAddress = string.Empty;
        var endpoint = BuildEndpoint(email, profile, smtpFromAddress: "noreply@host.example");

        await endpoint.HandleAsync(ConfirmationProfiles.Request("Ada Lovelace"), CancellationToken.None);

        Assert.Equal("noreply@host.example", email.Sent[1].FromAddress);
    }

    [Fact]
    public async Task HandleAsync_WithHoneypotFilled_SendsNoConfirmation()
    {
        var email = new RecordingEmailService();
        var endpoint = BuildEndpoint(email, ConfirmationProfiles.Enabled());
        var request = ConfirmationProfiles.Request("Ada Lovelace");
        request.Website = "https://spam.example";

        await endpoint.HandleAsync(request, CancellationToken.None);

        Assert.Empty(email.Sent);
    }

    private static SubmitContactForm BuildEndpoint(
        RecordingEmailService email, ContactSiteProfile profile, string smtpFromAddress = "noreply@default.example")
    {
        var options = new ContactFormOptions { Recipient = "inbox@example.com" };
        options.Sites["mysite"] = profile;

        return Factory.Create<SubmitContactForm>(
            _ => { },
            email,
            Options.Create(options),
            Options.Create(new SmtpOptions { FromAddress = smtpFromAddress }),
            NullLogger<SubmitContactForm>.Instance);
    }
}
