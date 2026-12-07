using System.Net;
using Email.Abstractions;
using Email.Abstractions.Abstractions;
using Email.Smtp.Configuration;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RateLimiting.Defaults.Policies;

namespace ContactForm;

public sealed class SubmitContactForm(
    IEmailService emailService,
    IOptions<ContactFormOptions> contactOptions,
    IOptions<SmtpOptions> smtpOptions,
    ILogger<SubmitContactForm> logger)
    : Endpoint<SubmitContactFormRequest, SubmitContactFormResponse>
{
    private readonly ContactFormOptions _options = contactOptions.Value;
    private readonly SmtpOptions _smtp = smtpOptions.Value;

    public override void Configure()
    {
        Post("/contact");
        AllowAnonymous();
        Options(x => x.RequireRateLimiting(RateLimitPolicies.PublicWrite));
        Summary(s =>
        {
            s.Summary = "Submit a public contact-form message";
            s.Description =
                "Anonymous public endpoint for a website contact form. Validates the submission and emails it to the contact " +
                "inbox. The `website` field is a honeypot — if non-empty the " +
                "submission is silently dropped (still returns 200) as spam.";
        });
    }

    public override async Task HandleAsync(SubmitContactFormRequest req, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(req.Website))
        {
            logger.LogInformation(
                "Contact form submission dropped: honeypot field populated (likely spam)");
            Response = new SubmitContactFormResponse { Ok = true };
            await Send.OkAsync(Response, ct);
            return;
        }

        if (!string.IsNullOrWhiteSpace(req.SiteId))
        {
            await SendMeetingRequestAsync(req, req.SiteId.Trim(), ct);
            return;
        }

        var name = req.Name.Trim();
        var email = req.Email.Trim();
        var company = req.Company?.Trim() ?? string.Empty;
        var message = req.Message.Trim();

        var emailMessage = new EmailMessage
        {
            To = new EmailRecipient { Address = _options.Recipient },
            FromAddress = _smtp.FromAddress,
            FromName = "Website Contact Form",
            ReplyTo = email,
            Subject = $"Contact form — {name}",
            HtmlBody = BuildHtmlBody(name, email, company, message),
            PlainTextBody = BuildPlainTextBody(name, email, company, message),
        };

        var result = await emailService.SendAsync(emailMessage, ct);
        if (!result.IsSuccess)
        {
            logger.LogError(
                "Contact form email delivery failed: {Error}", result.ErrorMessage);
            await Send.StringAsync(
                "Unable to send your message right now. Please try again later.",
                StatusCodes.Status502BadGateway,
                cancellation: ct);
            return;
        }

        logger.LogInformation(
            "Contact form submission emailed to {Recipient}", _options.Recipient);
        Response = new SubmitContactFormResponse { Ok = true };
        await Send.OkAsync(Response, ct);
    }

    private async Task SendMeetingRequestAsync(SubmitContactFormRequest req, string siteId, CancellationToken ct)
    {
        if (!_options.Sites.TryGetValue(siteId, out var profile))
        {
            logger.LogWarning("Contact form submission rejected: unknown site id");
            AddError(r => r.SiteId, "Unknown site.");
            await Send.ErrorsAsync(StatusCodes.Status400BadRequest, ct);
            return;
        }

        var result = await emailService.SendAsync(MeetingRequestEmail.Build(req, profile, _smtp.FromAddress), ct);
        if (!result.IsSuccess)
        {
            logger.LogError(
                "Meeting request email delivery failed for site {SiteId}: {Error}", siteId, result.ErrorMessage);
            await Send.StringAsync(
                "Unable to send your request right now. Please try again later.",
                StatusCodes.Status502BadGateway,
                cancellation: ct);
            return;
        }

        logger.LogInformation("Meeting request emailed for site {SiteId}", siteId);
        if (profile.Confirmation.Enabled)
        {
            await SendConfirmationAsync(req, profile, siteId, ct);
        }

        Response = new SubmitContactFormResponse { Ok = true };
        await Send.OkAsync(Response, ct);
    }

    private async Task SendConfirmationAsync(
        SubmitContactFormRequest req, ContactSiteProfile profile, string siteId, CancellationToken ct)
    {
        var result = await emailService.SendAsync(ConfirmationEmail.Build(req, profile, _smtp.FromAddress), ct);
        if (!result.IsSuccess)
        {
            logger.LogWarning(
                "Contact confirmation email failed for site {SiteId}: {Error}", siteId, result.ErrorMessage);
        }
    }

    private static string BuildHtmlBody(string name, string email, string company, string message)
    {
        var companyRow = string.IsNullOrEmpty(company)
            ? string.Empty
            : $"<p><strong>Company:</strong> {WebUtility.HtmlEncode(company)}</p>";

        return $"""
            <h2>New contact-form submission</h2>
            <p><strong>Name:</strong> {WebUtility.HtmlEncode(name)}</p>
            <p><strong>Email:</strong> {WebUtility.HtmlEncode(email)}</p>
            {companyRow}
            <p><strong>Message:</strong></p>
            <p style="white-space:pre-wrap">{WebUtility.HtmlEncode(message)}</p>
            """;
    }

    private static string BuildPlainTextBody(string name, string email, string company, string message)
    {
        var companyLine = string.IsNullOrEmpty(company)
            ? string.Empty
            : $"Company: {company}\n";

        return $"New contact-form submission\n\n"
            + $"Name: {name}\n"
            + $"Email: {email}\n"
            + companyLine
            + $"\nMessage:\n{message}\n";
    }
}

/// <summary>
/// Request body for the public contact-form endpoint.
/// </summary>
public sealed class SubmitContactFormRequest
{
    /// <summary>Submitter's name. Required, length-capped.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Submitter's email address. Required, must be well-formed.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>The message body. Required, with a minimum and maximum length.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Optional company name.</summary>
    public string? Company { get; set; }

    public string? Website { get; set; }

    public string? SiteId { get; set; }

    public DateOnly? PreferredDay { get; set; }

    public string? TimeOfDay { get; set; }
}

/// <summary>
/// Response body for the public contact-form endpoint.
/// </summary>
public sealed class SubmitContactFormResponse
{
    public bool Ok { get; init; }
}
