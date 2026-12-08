// <copyright file="CreateItalianVatSectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.ItalianVat;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Validates <see cref="CreateItalianVatSectionCommand"/>; the uniqueness of the code is checked by the handler.
/// </summary>
public sealed class CreateItalianVatSectionCommandValidator : AbstractValidator<CreateItalianVatSectionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateItalianVatSectionCommandValidator"/> class.
    /// </summary>
    public CreateItalianVatSectionCommandValidator()
    {
        _ = RuleFor(c => c.RegisterType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The register type field is required.")
            .Must(type => ItalianVatVocabulary.RegisterTypes.Contains(type, StringComparer.Ordinal)).WithMessage("The selected register type is invalid.")
            .OverridePropertyName("register_type");
        _ = RuleFor(c => c.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The code field is required.")
            .AtMost(ItalianVatSection.CodeMaxLength, "code")
            .Must(code => code!.All(c => char.IsAsciiLetterOrDigit(c) || c == '-')).WithMessage("The code field format is invalid.")
            .OverridePropertyName("code");
        _ = RuleFor(c => c.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The name field is required.")
            .AtMost(ItalianVatSection.NameMaxLength, "name")
            .OverridePropertyName("name");
        _ = RuleFor(c => c.DocumentKind)
            .Must(kind => kind is null || ItalianVatVocabulary.DocumentKinds.Contains(kind, StringComparer.Ordinal))
            .WithMessage("The selected document kind is invalid.")
            .OverridePropertyName("document_kind");
    }
}
