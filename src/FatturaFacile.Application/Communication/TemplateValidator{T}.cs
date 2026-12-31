// <copyright file="TemplateValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules of a sent template.</summary>
/// <typeparam name="T">The command.</typeparam>
public abstract class TemplateValidator<T> : AbstractValidator<T>
{
    private const int EmailBodyLength = 20000;

    private const int ShortBodyLength = 1000;

    private const int SubjectLength = 255;

    private const string Braces = "Placeholders are written {{ name }}, with a lower-case name; no other braces are allowed.";

    /// <summary>Initializes a new instance of the <see cref="TemplateValidator{T}"/> class.</summary>
    /// <param name="input">Reads the template of the command.</param>
    protected TemplateValidator(Func<T, TemplateInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(c => input(c).Code).Must(CommunicationRules.IsCode).OverridePropertyName("code").WithMessage("Unsupported code.");
        _ = RuleFor(c => input(c).Channel).Must(v => CommunicationChannelCodes.All.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("channel").WithMessage("Unsupported channel.");
        _ = RuleFor(c => input(c).Locale).Must(v => CommunicationRules.NormalizeLocale(v) is not null)
            .OverridePropertyName("locale").WithMessage("Unsupported language.");
        _ = RuleFor(c => input(c).Subject).NotEmpty().When(c => string.Equals(input(c).Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal)).OverridePropertyName("subject");
        _ = RuleFor(c => input(c).Subject).MaximumLength(SubjectLength)
            .Must(v => v is null || v.AsSpan().IndexOfAny('\r', '\n') < 0).WithMessage("The subject is a single line.")
            .Must(v => !CommunicationText.HasStrayBraces(v)).WithMessage(Braces)
            .OverridePropertyName("subject");
        _ = RuleFor(c => input(c).Body).NotEmpty().Must(v => !CommunicationText.HasStrayBraces(v)).WithMessage(Braces).OverridePropertyName("body");
        _ = RuleFor(c => input(c).Body).MaximumLength(EmailBodyLength).When(c => string.Equals(input(c).Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal)).OverridePropertyName("body");
        _ = RuleFor(c => input(c).Body).MaximumLength(ShortBodyLength).When(c => !string.Equals(input(c).Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal)).OverridePropertyName("body");
    }
}
