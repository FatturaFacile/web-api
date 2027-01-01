// <copyright file="SeedDocumentRequirementsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="SeedDocumentRequirementsCommand"/>.</summary>
public sealed class SeedDocumentRequirementsCommandValidator : AbstractValidator<SeedDocumentRequirementsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SeedDocumentRequirementsCommandValidator"/> class.</summary>
    public SeedDocumentRequirementsCommandValidator()
    {
        _ = RuleFor(c => c.Country).Must(v => string.IsNullOrEmpty(v) || SupplierPortalVocabulary.Countries.Contains(v, StringComparer.Ordinal));
    }
}
