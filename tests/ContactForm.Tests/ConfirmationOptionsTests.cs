using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ContactForm.Tests;

public sealed class ConfirmationOptionsTests
{
    [Fact]
    public void AddContactForm_WithConfirmationEnabledWithoutBody_FailsWhenOptionsAreRead()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ContactForm:Recipient"] = "inbox@example.com",
                ["ContactForm:Sites:mysite:Recipient"] = "sales@example.com",
                ["ContactForm:Sites:mysite:Confirmation:Enabled"] = "true",
                ["ContactForm:Sites:mysite:Confirmation:Subject"] = "Thanks",
            })
            .Build();
        var services = new ServiceCollection().AddContactForm(configuration).BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() => services.GetRequiredService<IOptions<ContactFormOptions>>().Value);

        Assert.Contains("Confirmation", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AddContactForm_WithConfirmationInConfiguration_BindsIt()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ContactForm:Recipient"] = "inbox@example.com",
                ["ContactForm:Sites:mysite:Recipient"] = "sales@example.com",
                ["ContactForm:Sites:mysite:Confirmation:Enabled"] = "true",
                ["ContactForm:Sites:mysite:Confirmation:Subject"] = "Thanks",
                ["ContactForm:Sites:mysite:Confirmation:FallbackGreeting"] = "Hello,",
                ["ContactForm:Sites:mysite:Confirmation:Body"] = "We got it.",
            })
            .Build();
        var services = new ServiceCollection().AddContactForm(configuration).BuildServiceProvider();

        var confirmation = services.GetRequiredService<IOptions<ContactFormOptions>>().Value.Sites["mysite"].Confirmation;

        Assert.True(confirmation.Enabled);
        Assert.Equal("Thanks", confirmation.Subject);
        Assert.Equal("We got it.", confirmation.Body);
    }
}
