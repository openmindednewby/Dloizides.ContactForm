using Email.Abstractions;
using Email.Abstractions.Abstractions;

namespace ContactForm.Tests;

internal sealed class RecordingEmailService : IEmailService
{
    private readonly Queue<EmailResult> _results;

    public RecordingEmailService(params EmailResult[] results)
    {
        _results = new Queue<EmailResult>(results);
    }

    public List<EmailMessage> Sent { get; } = [];

    public Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        Sent.Add(message);
        return Task.FromResult(_results.Count > 0 ? _results.Dequeue() : EmailResult.Success());
    }

    public Task<EmailResult> SendTemplatedAsync(
        string templateName,
        EmailRecipient recipient,
        string subject,
        Dictionary<string, string> templateData,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();
}
