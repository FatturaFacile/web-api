// <copyright file="RecurringContractQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.RecurringContracts.PriceIndices;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The list filters of the contracts and the form of a price index rate.
/// </summary>
public sealed class RecurringContractQueryValidatorTests
{
    private readonly ListRecurringContractsQueryValidator _list = new();
    private readonly UpsertPriceIndexRateCommandValidator _rate = new();

    [Fact]
    public async Task List_AcceptsNoFiltersAndGoodFilters()
    {
        var none = await _list.ValidateAsync(new ListRecurringContractsQuery(new GridRequest(), new RecurringContractFilter()));
        var good = await _list.ValidateAsync(new ListRecurringContractsQuery(
            new GridRequest(),
            new RecurringContractFilter { CustomerId = Guid.NewGuid().ToString(), DueBefore = "2026-12-31", RenewingWithinDays = "30", Status = "active", Search = "abc" }));

        Assert.True(none.IsValid);
        Assert.True(good.IsValid);
    }

    [Fact]
    public async Task List_RefusesMalformedFilters()
    {
        var result = await _list.ValidateAsync(new ListRecurringContractsQuery(
            new GridRequest(),
            new RecurringContractFilter { CustomerId = "x", DueBefore = "31/12/2026", RenewingWithinDays = "soon" }));

        Assert.Equal(["customer_id", "due_before", "renewing_within_days"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Rate_AcceptsACompleteRate()
    {
        var result = await _rate.ValidateAsync(ValidRate());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Rate_RequiresTheIndexThePeriodAndTheValue()
    {
        var result = await _rate.ValidateAsync(new UpsertPriceIndexRateCommand());

        Assert.Equal(["index_type", "index_value", "period"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData("none", "2026-01", 1.0, false)]
    [InlineData("istat_foi", "2026-13x", 1.0, false)]
    [InlineData("istat_foi", "2026-01", 0.0, false)]
    [InlineData("istat_foi", "2026-01", 1_000_000.0, false)]
    [InlineData("swiss_ipc", "2026-01", 104.5, true)]
    public async Task Rate_ChecksEachField(string type, string period, double value, bool valid)
    {
        var command = new UpsertPriceIndexRateCommand
        {
            IndexType = new Optional<string?>(type),
            Period = new Optional<string?>(period),
            IndexValue = new Optional<decimal?>(Math.Round((decimal)value, 8, MidpointRounding.ToEven)),
        };

        var result = await _rate.ValidateAsync(command);

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Rate_RefusesALongSourceReference()
    {
        var result = await _rate.ValidateAsync(ValidRate() with { SourceReference = new Optional<string?>(new string('s', 256)) });

        Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, "source_reference", StringComparison.Ordinal));
    }

    private static UpsertPriceIndexRateCommand ValidRate() => new()
    {
        IndexType = new Optional<string?>("istat_foi"),
        Period = new Optional<string?>("2026-01"),
        IndexValue = new Optional<decimal?>(120.5m),
    };
}
