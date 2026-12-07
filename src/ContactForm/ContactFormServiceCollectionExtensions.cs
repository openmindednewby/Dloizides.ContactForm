using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactForm;

public static class ContactFormServiceCollectionExtensions
{
    private const string RecipientRequiredMessage = "ContactForm:Recipient is required.";
    private const string ConfirmationIncompleteMessage = "ContactForm:Sites:*:Confirmation needs Subject, FallbackGreeting and Body when Enabled.";

    /// <summary>Binds <see cref="ContactFormOptions"/> from the ContactForm section; startup fails when Recipient is missing.</summary>
    public static IServiceCollection AddContactForm(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ContactFormOptions>()
            .Bind(configuration.GetSection(ContactFormOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Recipient), RecipientRequiredMessage)
            .Validate(options => options.Sites.Values.All(site => IsComplete(site.Confirmation)), ConfirmationIncompleteMessage)
            .ValidateOnStart();
        return services;
    }

    private static bool IsComplete(ContactConfirmation confirmation) =>
        !confirmation.Enabled
        || (!string.IsNullOrWhiteSpace(confirmation.Subject)
            && !string.IsNullOrWhiteSpace(confirmation.FallbackGreeting)
            && !string.IsNullOrWhiteSpace(confirmation.Body));
}
