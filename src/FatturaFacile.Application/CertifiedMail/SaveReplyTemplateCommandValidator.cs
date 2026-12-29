// <copyright file="SaveReplyTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.CertifiedMail;
using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Validates <see cref="SaveReplyTemplateCommand"/>.</summary>
public sealed partial class SaveReplyTemplateCommandValidator : AbstractValidator<SaveReplyTemplateCommand>
{
    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <summary>Initializes a new instance of the <see cref="SaveReplyTemplateCommandValidator"/> class.</summary>
    public SaveReplyTemplateCommandValidator()
    {
        Required(c => c.Code, "code", 60);
        Required(c => c.Jurisdiction, "jurisdiction", 2);
        Required(c => c.Locale, "locale", 2);
        Required(c => c.Name, "name", 190);
        Required(c => c.SubjectTemplate, "subject_template", 255);
        Required(c => c.BodyTemplate, "body_template", 20000);
        _ = RuleFor(c => c.Code.Value)
            .Must(v => string.IsNullOrEmpty(v) || CodePattern.IsMatch(v))
            .WithMessage("The code may contain only lower case letters, digits and underscores.").OverridePropertyName("code");
        _ = RuleFor(c => c.Jurisdiction.Value)
            .Must(v => string.IsNullOrEmpty(v) || string.Equals(v, CertifiedMailVocabulary.Italy, StringComparison.Ordinal) || string.Equals(v, CertifiedMailVocabulary.Switzerland, StringComparison.Ordinal))
            .WithMessage("The selected jurisdiction is invalid.").OverridePropertyName("jurisdiction");
        _ = RuleFor(c => c.Locale.Value)
            .Must(v => string.IsNullOrEmpty(v) || Locales.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected locale is invalid.").OverridePropertyName("locale");
        _ = RuleFor(c => c.ApplicableCategories.Value)
            .Must(v => v?.All(c => CertifiedMailVocabulary.ActCategories.Contains(c, StringComparer.Ordinal)) != false)
            .WithMessage("The selected applicable categories are invalid.").OverridePropertyName("applicable_categories");
    }

    [GeneratedRegex("^[a-z0-9_]+$", RegexOptions.None, 1000)]
    private static partial Regex CodePattern { get; }

    private void Required(Func<SaveReplyTemplateCommand, Optional<string?>> field, string name, int length)
    {
        _ = RuleFor(c => field(c).Value).NotEmpty().OverridePropertyName(name).When(c => c.Id is null || field(c).HasValue);
        _ = RuleFor(c => field(c).Value).MaximumLength(length).OverridePropertyName(name);
    }
}
