using System.Net;
using System.Net.Http.Json;
using Email.Abstractions.Abstractions;
using Email.Smtp.Configuration;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RateLimiting.Defaults.Extensions;

namespace ContactForm.Tests;

public sealed class ContactFormRateLimitTests : IAsyncLifetime
{
    private readonly RecordingEmailService _email = new();
    private WebApplication? _app;

    public Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["RateLimiting:PublicWrite:PermitLimit"] = "1",
            ["RateLimiting:PublicWrite:WindowSeconds"] = "60",
            ["ContactForm:Recipient"] = "inbox@example.com",
            ["ContactForm:Sites:mysite:Recipient"] = "sales@example.com",
            ["ContactForm:Sites:mysite:SubjectTag"] = "My site",
            ["ContactForm:Sites:mysite:Confirmation:Enabled"] = "true",
            ["ContactForm:Sites:mysite:Confirmation:Subject"] = "We have received your message",
            ["ContactForm:Sites:mysite:Confirmation:FallbackGreeting"] = "Hello,",
            ["ContactForm:Sites:mysite:Confirmation:Body"] = "Thank you for contacting us.",
        });
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IEmailService>(_email);
        builder.Services.Configure<SmtpOptions>(o => o.FromAddress = "noreply@example.com");
        builder.Services.AddContactForm(builder.Configuration);
        builder.Services.AddAuthorization();
        builder.Services.AddFastEndpoints(o =>
        {
            o.DisableAutoDiscovery = true;
            o.Assemblies = [ContactFormEndpoints.Assembly];
        });
        builder.AddRateLimitingDefaults();
        _app = builder.Build();
        _app.UseAuthorization();
        _app.UseRateLimiter();
        _app.UseFastEndpoints();
        return _app.StartAsync(CancellationToken.None);
    }

    public async Task DisposeAsync()
    {
        if (_app is not null)
        {
            await _app.DisposeAsync();
        }
    }

    [Fact]
    public async Task Submit_WithConfirmationEnabledOverPermitLimit_Returns429AndSendsNoMoreEmail()
    {
        var client = _app?.GetTestClient() ?? throw new InvalidOperationException("Host not started.");
        var request = new { name = "Ada Visitor", email = "visitor@example.com", message = "Please call me about a demo.", siteId = "mysite" };
        using var first = await client.PostAsJsonAsync("/contact", request, CancellationToken.None);

        using var second = await client.PostAsJsonAsync("/contact", request, CancellationToken.None);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
        Assert.Equal(2, _email.Sent.Count);
    }
}
