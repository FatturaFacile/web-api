// <copyright file="TemplatePreviewValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules of a preview.</summary>
/// <typeparam name="T">The query.</typeparam>
public abstract class TemplatePreviewValidator<T> : AbstractValidator<T>
{
    private const int SubjectLength = 255;

    private const int BodyLength = 20000;

    private const string Braces = "Placeholders are written {{ name }}, with a lower-case name; no other braces are allowed.";

    /// <summary>Initializes a new instance of the <see cref="TemplatePreviewValidator{T}"/> class.</summary>
    /// <param name="input">Reads the preview of the query.</param>
    protected TemplatePreviewValidator(Func<T, TemplatePreviewInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        _ = RuleFor(c => input(c).Subject).MaximumLength(SubjectLength)
            .Must(v => v is null || v.AsSpan().IndexOfAny('\r', '\n') < 0).WithMessage("The subject is a single line.")
            .Must(v => !CommunicationText.HasStrayBraces(v)).WithMessage(Braces)
            .OverridePropertyName("subject");
        _ = RuleFor(c => input(c).Body).NotEmpty().When(c => input(c).TemplateId is null).OverridePropertyName("body");
        _ = RuleFor(c => input(c).Body).MaximumLength(BodyLength).Must(v => !CommunicationText.HasStrayBraces(v)).WithMessage(Braces).OverridePropertyName("body");
        _ = RuleFor(c => input(c).DocumentType)
            .Must(v => string.Equals(v, CommunicationPlaceholders.Invoice, StringComparison.Ordinal) || string.Equals(v, CommunicationPlaceholders.Quote, StringComparison.Ordinal))
            .When(c => input(c).DocumentType is not null || input(c).DocumentId is not null)
            .OverridePropertyName("document_type").WithMessage("Choose invoice or quote as the document type.");
        _ = RuleFor(c => input(c).Variables).Must(CommunicationRules.AreVariables).OverridePropertyName("variables").WithMessage("Variables are at most 50 short texts or numbers.");
    }
}
