// <copyright file="ListSupplierRisksQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListSupplierRisksQuery"/>.</summary>
public sealed class ListSupplierRisksQueryValidator : AbstractValidator<ListSupplierRisksQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSupplierRisksQueryValidator"/> class.</summary>
    public ListSupplierRisksQueryValidator()
    {
        _ = RuleFor(c => c.Level).Must(l => l is null || SupplierPortalVocabulary.RiskLevels.Contains(l, StringComparer.Ordinal)).WithMessage("Unknown risk level.");
        _ = RuleFor(c => c.MinLevel).Must(l => l is null || SupplierPortalVocabulary.RiskLevels.Contains(l, StringComparer.Ordinal)).WithMessage("Unknown risk level.");
    }
}
