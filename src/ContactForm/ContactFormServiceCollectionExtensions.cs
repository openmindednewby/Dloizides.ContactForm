using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContactForm;

public static class ContactFormServiceCollectionExtensions
{
    /// <summary>Binds <see cref="ContactFormOptions"/> from the ContactForm configuration section.</summary>
    public static IServiceCollection AddContactForm(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ContactFormOptions>(configuration.GetSection(ContactFormOptions.SectionName));
        return services;
    }
}
