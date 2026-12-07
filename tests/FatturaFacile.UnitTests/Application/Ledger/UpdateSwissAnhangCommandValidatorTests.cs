// <copyright file="UpdateSwissAnhangCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.SwissAnhang;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UpdateSwissAnhangCommandValidatorTests
{
    private readonly UpdateSwissAnhangCommandValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsAnEmptyUpdate() =>
        Assert.True((await _validator.ValidateAsync(new UpdateSwissAnhangCommand { FiscalYearId = Guid.NewGuid() })).IsValid);

    [Fact]
    public async Task Validate_AcceptsEveryFieldWithinItsLimits()
    {
        var command = new UpdateSwissAnhangCommand
        {
            FteBand = new Optional<string?>(SwissAnhangFteBands.UpTo250),
            ValuationPrinciples = new Optional<string?>("Historical cost"),
            PledgedAssetsAmount = new Optional<decimal?>(0m),
            PledgedAssetsDetails = new Optional<string?>(new string('a', SwissStatutoryNote.DetailsMaxLength)),
            LeasingCommitmentsAmount = new Optional<decimal?>(10m),
            LeasingCommitmentsDetails = new Optional<string?>("Lease"),
            PensionFundLiabilitiesAmount = new Optional<decimal?>(5m),
            PensionFundLiabilitiesDetails = new Optional<string?>("Fund"),
            SubsequentEvents = new Optional<string?>(new string('a', SwissStatutoryNote.SubsequentEventsMaxLength)),
            AuditorFeesAudit = new Optional<decimal?>(1m),
            AuditorFeesOther = new Optional<decimal?>(2m),
        };

        Assert.True((await _validator.ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsExplicitNullsThatClearTheFields()
    {
        var command = new UpdateSwissAnhangCommand
        {
            FteBand = new Optional<string?>(value: null),
            PledgedAssetsAmount = new Optional<decimal?>(value: null),
            SubsequentEvents = new Optional<string?>(value: null),
        };

        Assert.True((await _validator.ValidateAsync(command)).IsValid);
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownBandNegativeAmountsAndLongTexts()
    {
        var command = new UpdateSwissAnhangCommand
        {
            FteBand = new Optional<string?>("huge"),
            ValuationPrinciples = new Optional<string?>(new string('a', SwissStatutoryNote.ValuationMaxLength + 1)),
            PledgedAssetsAmount = new Optional<decimal?>(-1m),
            PledgedAssetsDetails = new Optional<string?>(new string('a', SwissStatutoryNote.DetailsMaxLength + 1)),
            LeasingCommitmentsAmount = new Optional<decimal?>(-1m),
            LeasingCommitmentsDetails = new Optional<string?>(new string('a', SwissStatutoryNote.DetailsMaxLength + 1)),
            PensionFundLiabilitiesAmount = new Optional<decimal?>(-1m),
            PensionFundLiabilitiesDetails = new Optional<string?>(new string('a', SwissStatutoryNote.DetailsMaxLength + 1)),
            SubsequentEvents = new Optional<string?>(new string('a', SwissStatutoryNote.SubsequentEventsMaxLength + 1)),
            AuditorFeesAudit = new Optional<decimal?>(-1m),
            AuditorFeesOther = new Optional<decimal?>(-1m),
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(
            [
                "auditor_fees_audit",
                "auditor_fees_other",
                "fte_band",
                "leasing_commitments_amount",
                "leasing_commitments_details",
                "pension_fund_liabilities_amount",
                "pension_fund_liabilities_details",
                "pledged_assets_amount",
                "pledged_assets_details",
                "subsequent_events",
                "valuation_principles",
            ],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }
}
