// <copyright file="SaveConsignmentAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="SaveConsignmentAgreementCommand"/>.
/// </summary>
public sealed class SaveConsignmentAgreementCommandValidator : AbstractValidator<SaveConsignmentAgreementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveConsignmentAgreementCommandValidator"/> class.
    /// </summary>
    public SaveConsignmentAgreementCommandValidator()
    {
        _ = When(c => c.Id == null, () =>
        {
            _ = RuleFor(c => c.PartnerId.Value).NotNull().OverridePropertyName("partner_id");
            _ = RuleFor(c => c.Direction.Value).NotEmpty().OverridePropertyName("direction");
            _ = RuleFor(c => c.AgreementType.Value).NotEmpty().OverridePropertyName("agreement_type");
            _ = RuleFor(c => c.Status.HasValue).Equal(toCompare: false).OverridePropertyName("status").WithMessage("The status field is prohibited.");
        });
        _ = RuleFor(c => c.Direction.Value).Must(v => v is null || ConsignmentVocabulary.Directions.Contains(v, StringComparer.Ordinal)).OverridePropertyName("direction").WithMessage("The selected direction is invalid.");
        _ = RuleFor(c => c.AgreementType.Value).Must(v => v is null || ConsignmentVocabulary.AgreementTypes.Contains(v, StringComparer.Ordinal)).OverridePropertyName("agreement_type").WithMessage("The selected agreement type is invalid.");
        _ = RuleFor(c => c.FiscalJurisdiction.Value).Must(v => v is null || ConsignmentVocabulary.Jurisdictions.Contains(v, StringComparer.Ordinal)).OverridePropertyName("fiscal_jurisdiction").WithMessage("The selected fiscal jurisdiction is invalid.");
        _ = RuleFor(c => c.Status.Value).Must(v => v is null || ConsignmentVocabulary.AgreementStatuses.Contains(v, StringComparer.Ordinal)).OverridePropertyName("status").WithMessage("The selected status is invalid.");
        _ = RuleFor(c => c.StatutoryMaxDaysLimit.Value).InclusiveBetween(1, 1825).OverridePropertyName("statutory_max_days_limit");
        _ = RuleFor(c => c.MinStockThreshold.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("min_stock_threshold");
        _ = RuleFor(c => c.MaxStockThreshold.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("max_stock_threshold");
    }
}
