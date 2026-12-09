// <copyright file="SwissAnhangPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.SwissAnhang;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SwissAnhangPayloadTests
{
    private static readonly Guid Year = Guid.NewGuid();

    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var command = await SwissAnhangPayload
            .Parse(Year, Json(/*lang=json,strict*/ """{ "fte_band": "up_to_50", "valuation_principles": "Cost", "pledged_assets_amount": 10.5, "pledged_assets_details": "Mortgage", "leasing_commitments_amount": "3", "leasing_commitments_details": "Lease", "pension_fund_liabilities_amount": 4, "pension_fund_liabilities_details": "Fund", "fire_insurance_values": [{ "asset": "Hall", "value": 100 }], "subsequent_events": "None", "auditor_fees_audit": 7, "auditor_fees_other": 1, "extra_disclosures": { "a": 1 } }"""))
            .EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(Year, command.FiscalYearId);
        Assert.Equal(("up_to_50", "Cost", 10.5m, "Mortgage"), (command.FteBand.Value, command.ValuationPrinciples.Value, command.PledgedAssetsAmount.Value, command.PledgedAssetsDetails.Value));
        Assert.Equal((3m, "Lease", 4m, "Fund"), (command.LeasingCommitmentsAmount.Value, command.LeasingCommitmentsDetails.Value, command.PensionFundLiabilitiesAmount.Value, command.PensionFundLiabilitiesDetails.Value));
        Assert.Equal(("None", 7m, 1m), (command.SubsequentEvents.Value, command.AuditorFeesAudit.Value, command.AuditorFeesOther.Value));
        Assert.Equal(JsonValueKind.Array, command.FireInsuranceValues.Value!.Value.ValueKind);
        Assert.Equal(JsonValueKind.Object, command.ExtraDisclosures.Value!.Value.ValueKind);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await SwissAnhangPayload.Parse(Year, Json("{}")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.False(command.FteBand.HasValue);
        Assert.False(command.PledgedAssetsAmount.HasValue);
        Assert.False(command.FireInsuranceValues.HasValue);
        Assert.False(command.SubsequentEvents.HasValue);
    }

    [Fact]
    public async Task Parse_KeepsExplicitNullsAndBlankTextsAsClearingValues()
    {
        var command = await SwissAnhangPayload
            .Parse(Year, Json(/*lang=json,strict*/ """{ "fte_band": null, "pledged_assets_amount": null, "subsequent_events": "", "fire_insurance_values": null }"""))
            .EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.True(command.FteBand.HasValue);
        Assert.Null(command.FteBand.Value);
        Assert.Null(command.PledgedAssetsAmount.Value);
        Assert.Null(command.SubsequentEvents.Value);
        Assert.True(command.FireInsuranceValues.HasValue);
        Assert.Null(command.FireInsuranceValues.Value);
    }

    [Fact]
    public async Task Parse_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => SwissAnhangPayload
            .Parse(Year, Json(/*lang=json,strict*/ """{ "fte_band": 5, "pledged_assets_amount": "lots", "fire_insurance_values": "x", "extra_disclosures": 3, "subsequent_events": true }"""))
            .EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["extra_disclosures", "fire_insurance_values", "fte_band", "pledged_assets_amount", "subsequent_events"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<UpdateSwissAnhangCommand>;
}
