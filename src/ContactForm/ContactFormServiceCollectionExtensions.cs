using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactForm;

public static class ContactFormServiceCollectionExtensions
{
    private const string RecipientRequiredMessage = "ContactForm:Recipient is required.";

    /// <summary>Binds <see cref="ContactFormOptions"/> from the ContactForm section; startup fails when Recipient is missing.</summary>
    public static IServiceCollection AddContactForm(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ContactFormOptions>()
            .Bind(configuration.GetSection(ContactFormOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Recipient), RecipientRequiredMessage)
            .ValidateOnStart();
        return services;
    }
}
