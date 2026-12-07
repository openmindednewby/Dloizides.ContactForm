using System.Net;
using Email.Abstractions;

namespace ContactForm;

public static class ConfirmationEmail
{
    public const int MaxFirstNameLength = 30;

    /// <summary>Builds the visitor's thank-you email from site copy only; no visitor text except a plain first name.</summary>
    public static EmailMessage Build(SubmitContactFormRequest req, ContactSiteProfile profile, string defaultFromAddress)
    {
        var confirmation = profile.Confirmation;
        var greeting = GreetingFor(FirstNameOf(req.Name), confirmation);
        var fromAddress = string.IsNullOrWhiteSpace(confirmation.FromAddress) ? defaultFromAddress : confirmation.FromAddress;

        return new EmailMessage
        {
            To = new EmailRecipient { Address = req.Email.Trim() },
            FromAddress = fromAddress,
            FromName = confirmation.FromName,
            ReplyTo = profile.Recipient,
            Subject = confirmation.Subject,
            PlainTextBody = $"{greeting}\n\n{confirmation.Body}\n",
            HtmlBody = $"""
                <p>{WebUtility.HtmlEncode(greeting)}</p>
                <p style="white-space:pre-wrap">{WebUtility.HtmlEncode(confirmation.Body)}</p>
                """,
        };
    }

    private static string GreetingFor(string firstName, ContactConfirmation confirmation) =>
        firstName.Length == 0 || !confirmation.Greeting.Contains(ContactConfirmation.FirstNamePlaceholder, StringComparison.Ordinal)
            ? confirmation.FallbackGreeting
            : confirmation.Greeting.Replace(ContactConfirmation.FirstNamePlaceholder, firstName, StringComparison.Ordinal);

    private static string FirstNameOf(string name)
    {
        var first = name.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;
        return first.Length <= MaxFirstNameLength && first.All(IsNameCharacter) ? first : string.Empty;
    }

    private static bool IsNameCharacter(char c) => char.IsLetter(c) || c is '-' or '\'';
}
