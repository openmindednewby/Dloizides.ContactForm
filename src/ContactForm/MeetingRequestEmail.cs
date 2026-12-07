using System.Globalization;
using System.Net;
using Email.Abstractions;

namespace ContactForm;

public static class MeetingRequestEmail
{
    private const string DayFormat = "ddd d MMM yyyy";

    /// <summary>Builds the meeting-request email for a site profile, replying to the visitor.</summary>
    public static EmailMessage Build(SubmitContactFormRequest req, ContactSiteProfile profile, string fromAddress)
    {
        var name = req.Name.Trim();
        var email = req.Email.Trim();
        var day = req.PreferredDay?.ToString(DayFormat, CultureInfo.InvariantCulture) ?? string.Empty;
        var timeOfDay = req.TimeOfDay?.Trim() ?? string.Empty;
        var message = req.Message.Trim();
        var subjectDay = day.Length == 0 ? string.Empty : $", {day}";

        return new EmailMessage
        {
            To = new EmailRecipient { Address = profile.Recipient },
            FromAddress = fromAddress,
            FromName = "Website Meeting Request",
            ReplyTo = email,
            Subject = $"[{profile.SubjectTag}] Meeting request: {name}{subjectDay}",
            HtmlBody = BuildHtmlBody(profile.SourceLine, name, email, day, timeOfDay, message),
            PlainTextBody = $"{profile.SourceLine}\n\n"
                + $"Name: {name}\n"
                + $"Email: {email}\n"
                + $"Preferred day: {day}\n"
                + $"Time of day: {timeOfDay}\n"
                + $"\nRequest:\n{message}\n",
        };
    }

    private static string BuildHtmlBody(
        string sourceLine, string name, string email, string day, string timeOfDay, string message) => $"""
        <p>{WebUtility.HtmlEncode(sourceLine)}</p>
        <p><strong>Name:</strong> {WebUtility.HtmlEncode(name)}</p>
        <p><strong>Email:</strong> {WebUtility.HtmlEncode(email)}</p>
        <p><strong>Preferred day:</strong> {WebUtility.HtmlEncode(day)}</p>
        <p><strong>Time of day:</strong> {WebUtility.HtmlEncode(timeOfDay)}</p>
        <p><strong>Request:</strong></p>
        <p style="white-space:pre-wrap">{WebUtility.HtmlEncode(message)}</p>
        """;
}
