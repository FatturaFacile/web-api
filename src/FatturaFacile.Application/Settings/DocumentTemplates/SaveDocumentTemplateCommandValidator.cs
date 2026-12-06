// <copyright file="SaveDocumentTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;
using FluentValidation;

namespace FatturaFacile.Application.Settings.DocumentTemplates;

/// <summary>
/// Validates <see cref="SaveDocumentTemplateCommand"/> (Laravel "DocumentTemplateController@update" rules).
/// </summary>
public sealed class SaveDocumentTemplateCommandValidator : AbstractValidator<SaveDocumentTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDocumentTemplateCommandValidator"/> class.
    /// </summary>
    public SaveDocumentTemplateCommandValidator()
    {
        _ = RuleFor(c => c.DocumentType)
            .Must(DocumentTemplateTypes.IsValid)
            .WithMessage("The selected type is invalid.")
            .OverridePropertyName("type");

        _ = When(c => c.LogoBase64.Value is not null, () =>
        {
            _ = RuleFor(c => c.LogoBase64.Value)
                .MaximumLength(DocumentLogo.MaxBase64Length)
                .OverridePropertyName("logo_base64");
            _ = RuleFor(c => c.LogoBase64.Value)
                .Must(logo => DocumentLogo.TryCreateDataUri(logo, out _))
                .When(c => c.LogoBase64.Value!.Length <= DocumentLogo.MaxBase64Length)
                .WithMessage("The logo must be a PNG or JPEG image of at most 512 KB.")
                .OverridePropertyName("logo_base64");
        });

        _ = When(c => c.PrimaryColor.Value is not null, () =>
            RuleFor(c => c.PrimaryColor.Value)
                .Must(DocumentTemplate.IsHexColor)
                .WithMessage("The primary color field format is invalid.")
                .OverridePropertyName("primary_color"));

        _ = When(c => c.SecondaryColor.Value is not null, () =>
            RuleFor(c => c.SecondaryColor.Value)
                .Must(DocumentTemplate.IsHexColor)
                .WithMessage("The secondary color field format is invalid.")
                .OverridePropertyName("secondary_color"));

        _ = When(c => c.FooterText.Value is not null, () =>
            RuleFor(c => c.FooterText.Value)
                .MaximumLength(DocumentTemplate.FooterMaxLength)
                .OverridePropertyName("footer_text"));
    }
}
