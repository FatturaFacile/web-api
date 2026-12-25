// <copyright file="ResponsibilityCenterValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ResponsibilityCenters;

namespace FatturaFacile.UnitTests.Application.ResponsibilityCenters;

public sealed class ResponsibilityCenterValidatorTests
{
    [Fact]
    public void SaveCenter_RequiresTheIdentityOnCreation()
    {
        var result = new SaveResponsibilityCenterCommandValidator().Validate(new SaveResponsibilityCenterCommand());

        Assert.Equal(["code", "name", "center_type"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void SaveCenter_RefusesUnknownCodesAndRanges()
    {
        var command = new SaveResponsibilityCenterCommand
        {
            Id = Guid.NewGuid(),
            CenterType = new Optional<string?>("X"),
            Currency = new Optional<string?>("USD"),
            InternalTransferPricingRule = new Optional<string?>("X"),
            InvestedCapital = new Optional<decimal?>(-1m),
            InternalMarkupPct = new Optional<decimal?>(1001m),
        };

        var result = new SaveResponsibilityCenterCommandValidator().Validate(command);

        Assert.Equal(5, result.Errors.Count);
    }

    [Fact]
    public void RecordTransfer_RequiresTheFields()
    {
        var command = new RecordInternalTransferCommand(null, null, null, null, 0m, null, "X", -1m, -1m, null);

        var result = new RecordInternalTransferCommandValidator().Validate(command);

        Assert.All(
            ["from_center_id", "to_center_id", "transfer_date", "description", "unit_cost", "quantity", "pricing_rule", "markup_pct", "transfer_price"],
            field => Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, field, StringComparison.Ordinal)));
    }

    [Fact]
    public void Periods_MustBeOrdered()
    {
        var from = new DateOnly(2026, 2, 1);
        var to = new DateOnly(2026, 1, 1);

        Assert.False(new GetCenterPnlQueryValidator().Validate(new GetCenterPnlQuery(Guid.NewGuid(), from, to)).IsValid);
        Assert.False(new GetPnlOverviewQueryValidator().Validate(new GetPnlOverviewQuery(from, to)).IsValid);
        Assert.True(new GetPnlOverviewQueryValidator().Validate(new GetPnlOverviewQuery(from, To: null)).IsValid);
    }
}
