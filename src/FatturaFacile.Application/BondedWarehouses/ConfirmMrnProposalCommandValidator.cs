// <copyright file="ConfirmMrnProposalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Validates <see cref="ConfirmMrnProposalCommand"/>.
/// </summary>
public sealed class ConfirmMrnProposalCommandValidator : AbstractValidator<ConfirmMrnProposalCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmMrnProposalCommandValidator"/> class.
    /// </summary>
    public ConfirmMrnProposalCommandValidator()
    {
        _ = RuleFor(x => x.Choices.AuthorizationId).NotEmpty().OverridePropertyName("authorization_id");
        _ = RuleFor(x => x.Choices.VatRatePercent).NotNull().InclusiveBetween(0m, 100m).OverridePropertyName("vat_rate_percent");
        _ = RuleFor(x => x.Choices.DutyRatePercent).InclusiveBetween(0m, 100m).OverridePropertyName("duty_rate_percent");
        _ = RuleFor(x => x.Choices.Quantity).GreaterThan(0m).LessThanOrEqualTo(999_999_999_999.9999m).OverridePropertyName("quantity");
        _ = RuleFor(x => x.Choices.UnitOfMeasure).MaximumLength(10).OverridePropertyName("unit_of_measure");
        _ = RuleFor(x => x.Choices.CountryOfOrigin)
            .Must(v => v is null || (v.Length == 2 && v.All(char.IsAsciiLetter))).WithMessage("The country of origin must be 2 letters.")
            .OverridePropertyName("country_of_origin");
    }
}
