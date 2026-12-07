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
                ["ContactForm:Sites:finreg:Recipient"] = "sales@example.com",
                ["ContactForm:Sites:finreg:SubjectTag"] = "FinReg website",
                ["ContactForm:Sites:finreg:SourceLine"] = "Sent from the contact form.",
            })
            .Build();
        var services = new ServiceCollection().AddContactForm(configuration).BuildServiceProvider();

        var options = services.GetRequiredService<IOptions<ContactFormOptions>>().Value;

        Assert.Equal("inbox@example.com", options.Recipient);
        Assert.Equal("sales@example.com", options.Sites["FINREG"].Recipient);
        Assert.Equal("FinReg website", options.Sites["finreg"].SubjectTag);
        Assert.Equal("Sent from the contact form.", options.Sites["finreg"].SourceLine);
    }

    [Fact]
    public void AddContactForm_WithoutSection_KeepsDefaultRecipientAndNoSites()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection().AddContactForm(configuration).BuildServiceProvider();

        var options = services.GetRequiredService<IOptions<ContactFormOptions>>().Value;

        Assert.Equal("hello@dloizides.com", options.Recipient);
        Assert.Empty(options.Sites);
    }

    [Fact]
    public void Assembly_WhenRead_HoldsTheContactEndpoint()
    {
        var expected = typeof(SubmitContactForm).Assembly;

        var assembly = ContactFormEndpoints.Assembly;

        Assert.Same(expected, assembly);
    }
}
