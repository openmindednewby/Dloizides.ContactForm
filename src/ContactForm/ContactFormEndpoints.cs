using System.Reflection;

namespace ContactForm;

public static class ContactFormEndpoints
{
    /// <summary>The assembly holding the contact endpoint, for the FastEndpoints Assemblies option.</summary>
    public static Assembly Assembly { get; } = typeof(SubmitContactForm).Assembly;
}
