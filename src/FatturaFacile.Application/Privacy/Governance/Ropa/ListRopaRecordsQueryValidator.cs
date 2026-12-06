// <copyright file="ListRopaRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance.Consents;
using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Validates <see cref="ListRopaRecordsQuery"/> with the inline rules of Laravel "RopaController::index".
/// </summary>
public sealed class ListRopaRecordsQueryValidator : AbstractValidator<ListRopaRecordsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRopaRecordsQueryValidator"/> class.
    /// </summary>
    public ListRopaRecordsQueryValidator()
    {
        _ = RuleFor(q => q.LegalBasis)
            .Must(RopaLegalBases.IsValid)
            .WithMessage("The selected legal basis is invalid.")
            .OverridePropertyName("legal_basis")
            .When(q => !string.IsNullOrWhiteSpace(q.LegalBasis));
        _ = RuleFor(q => q.CrossBorder)
            .Must(value => ListConsentLedgerQueryValidator.BooleanValues.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("The cross border field must be true or false.")
            .OverridePropertyName("cross_border")
            .When(q => !string.IsNullOrWhiteSpace(q.CrossBorder));
        _ = RuleFor(q => q.IsActive)
            .Must(value => ListConsentLedgerQueryValidator.BooleanValues.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("The is active field must be true or false.")
            .OverridePropertyName("is_active")
            .When(q => !string.IsNullOrWhiteSpace(q.IsActive));
    }
}
