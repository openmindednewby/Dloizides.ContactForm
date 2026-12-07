using FastEndpoints;
using FluentValidation;
using Validation.Defaults.Rules;

namespace ContactForm;

public sealed class SubmitContactFormRequestValidator : Validator<SubmitContactFormRequest>
{
    /// <summary>Maximum accepted length of the submitter's name.</summary>
    public const int MaxNameLength = 200;

    /// <summary>Maximum accepted length of the email address.</summary>
    public const int MaxEmailLength = 320;

    /// <summary>Maximum accepted length of the optional company field.</summary>
    public const int MaxCompanyLength = 200;

    /// <summary>Minimum accepted length of the message body.</summary>
    public const int MinMessageLength = 10;

    /// <summary>Maximum accepted length of the message body.</summary>
    public const int MaxMessageLength = 5000;

    public const int MaxSiteIdLength = 64;

    public const int MaxTimeOfDayLength = 40;

    private const int WestmostTimeZoneLagDays = 1;

    private static readonly char[] LineBreaks = ['\r', '\n'];

    public SubmitContactFormRequestValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(MaxNameLength)
            .Must(HasNoLineBreak).WithMessage("Name must be a single line.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(MaxEmailLength)
            .ValidEmail();

        RuleFor(x => x.Message)
            .NotEmpty()
            .MinimumLength(MinMessageLength)
            .MaximumLength(MaxMessageLength);

        RuleFor(x => x.Company)
            .MaximumLength(MaxCompanyLength)
            .When(x => !string.IsNullOrEmpty(x.Company));

        RuleFor(x => x.SiteId)
            .MaximumLength(MaxSiteIdLength)
            .When(x => !string.IsNullOrEmpty(x.SiteId));

        RuleFor(x => x.TimeOfDay)
            .MaximumLength(MaxTimeOfDayLength)
            .Must(HasNoLineBreak).WithMessage("Time of day must be a single line.")
            .When(x => !string.IsNullOrEmpty(x.TimeOfDay));

        RuleFor(x => x.PreferredDay)
            .Must(day => day >= EarliestCurrentDate(timeProvider))
            .WithMessage("Preferred day cannot be in the past.")
            .When(x => x.PreferredDay.HasValue);
    }

    private static DateOnly EarliestCurrentDate(TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime).AddDays(-WestmostTimeZoneLagDays);

    private static bool HasNoLineBreak(string? value) => value is null || value.IndexOfAny(LineBreaks) < 0;
}
