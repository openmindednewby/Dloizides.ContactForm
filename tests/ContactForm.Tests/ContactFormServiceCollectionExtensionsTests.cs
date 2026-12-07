using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ContactForm.Tests;

public sealed class ContactFormServiceCollectionExtensionsTests
{
    [Fact]
    public void AddContactForm_WithSiteInConfiguration_BindsRecipientAndSiteProfile()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ContactForm:Recipient"] = "inbox@example.com",
                ["ContactForm:Sites:mysite:Recipient"] = "sales@example.com",
                ["ContactForm:Sites:mysite:SubjectTag"] = "My site",
                ["ContactForm:Sites:mysite:SourceLine"] = "Sent from the contact form.",
            })
            .Build();
        var services = new ServiceCollection().AddContactForm(configuration).BuildServiceProvider();

        var options = services.GetRequiredService<IOptions<ContactFormOptions>>().Value;

        Assert.Equal("inbox@example.com", options.Recipient);
        Assert.Equal("sales@example.com", options.Sites["MYSITE"].Recipient);
        Assert.Equal("My site", options.Sites["mysite"].SubjectTag);
        Assert.Equal("Sent from the contact form.", options.Sites["mysite"].SourceLine);
    }

    [Fact]
    public void AddContactForm_WithoutRecipient_FailsWhenOptionsAreRead()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection().AddContactForm(configuration).BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() => services.GetRequiredService<IOptions<ContactFormOptions>>().Value);

        Assert.Contains("ContactForm:Recipient", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Assembly_WhenRead_HoldsTheContactEndpoint()
    {
        var expected = typeof(SubmitContactForm).Assembly;

        var assembly = ContactFormEndpoints.Assembly;

        Assert.Same(expected, assembly);
    }
}
