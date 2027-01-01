// <copyright file="SaveDocumentRequirementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SaveDocumentRequirementCommand"/>.</summary>
public sealed class SaveDocumentRequirementCommandValidator : AbstractValidator<SaveDocumentRequirementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveDocumentRequirementCommandValidator"/> class.</summary>
    public SaveDocumentRequirementCommandValidator()
    {
        _ = RuleFor(c => c.Input.Code).NotEmpty().When(c => c.Id is null);
        _ = RuleFor(c => c.Input.Name).NotEmpty().When(c => c.Id is null);
        _ = RuleFor(c => c.Input.Code).MaximumLength(40).Matches("^[A-Z0-9_]+$", System.Text.RegularExpressions.RegexOptions.NonBacktracking);
        _ = RuleFor(c => c.Input.Name).MaximumLength(150);
        _ = RuleFor(c => c.Input.Country).Must(v => v is null || SupplierPortalVocabulary.Countries.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(c => c.Input.ValidityDays).InclusiveBetween(1, 3650);
        _ = RuleFor(c => c.Input.AlertDays).InclusiveBetween(1, 365);
        _ = RuleFor(c => c.Input.SortOrder).InclusiveBetween(0, 65000);
        _ = RuleFor(c => c.Input.Criticality).Must(v => v is null || SupplierPortalVocabulary.Criticalities.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(c => c.Input.LegalReference).MaximumLength(255);
        _ = RuleFor(c => c.Input.IssuingAuthority).MaximumLength(150);
    }
}
