// <copyright file="UpdateSwissAnhangCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.SwissAnhang;

/// <summary>
/// Validates <see cref="UpdateSwissAnhangCommand"/> with the rules of Laravel "updateSwissAnhang": the band is one of the accepted
/// bands, the amounts are not negative and the texts are not longer than the columns.
/// </summary>
public sealed class UpdateSwissAnhangCommandValidator : AbstractValidator<UpdateSwissAnhangCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSwissAnhangCommandValidator"/> class.
    /// </summary>
    public UpdateSwissAnhangCommandValidator()
    {
        _ = When(c => c.FteBand.Value is not null, () =>
            RuleFor(c => c.FteBand.Value)
                .Must(SwissAnhangFteBands.IsValid)
                .WithMessage("The selected fte band is invalid.")
                .OverridePropertyName("fte_band"));
        Amount(c => c.PledgedAssetsAmount, "pledged_assets_amount");
        Amount(c => c.LeasingCommitmentsAmount, "leasing_commitments_amount");
        Amount(c => c.PensionFundLiabilitiesAmount, "pension_fund_liabilities_amount");
        Amount(c => c.AuditorFeesAudit, "auditor_fees_audit");
        Amount(c => c.AuditorFeesOther, "auditor_fees_other");
        Text(c => c.ValuationPrinciples, "valuation_principles", SwissStatutoryNote.ValuationMaxLength);
        Text(c => c.PledgedAssetsDetails, "pledged_assets_details", SwissStatutoryNote.DetailsMaxLength);
        Text(c => c.LeasingCommitmentsDetails, "leasing_commitments_details", SwissStatutoryNote.DetailsMaxLength);
        Text(c => c.PensionFundLiabilitiesDetails, "pension_fund_liabilities_details", SwissStatutoryNote.DetailsMaxLength);
        Text(c => c.SubsequentEvents, "subsequent_events", SwissStatutoryNote.SubsequentEventsMaxLength);
    }

    private void Amount(Func<UpdateSwissAnhangCommand, Optional<decimal?>> field, string name) =>
        _ = When(c => field(c).Value is not null, () =>
            RuleFor(c => field(c).Value.GetValueOrDefault())
                .GreaterThanOrEqualTo(0m)
                .WithMessage($"The {name.Replace('_', ' ')} field must be at least 0.")
                .OverridePropertyName(name));

    private void Text(Func<UpdateSwissAnhangCommand, Optional<string?>> field, string name, int max) =>
        _ = When(c => field(c).Value is not null, () =>
            RuleFor(c => field(c).Value)
                .MaximumLength(max)
                .WithMessage(string.Format(CultureInfo.InvariantCulture, "The {0} field must not be greater than {1} characters.", name.Replace('_', ' '), max))
                .OverridePropertyName(name));
}
