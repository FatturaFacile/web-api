// <copyright file="ExportAccrualReconciliationQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportAccrualReconciliationQueryValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Theory]
    [InlineData(null)]
    [InlineData("csv")]
    [InlineData("xlsx")]
    public async Task Validate_AcceptsTheKnownFormatsAndNone(string? format) =>
        Assert.True((await Validator().ValidateAsync(new ExportAccrualReconciliationQuery { Format = format })).IsValid);

    [Fact]
    public async Task Validate_RejectsAnUnknownFormat()
    {
        var result = await Validator().ValidateAsync(new ExportAccrualReconciliationQuery { Format = "pdf" });

        Assert.Equal("format", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public async Task Validate_AppliesTheSharedFilterRules()
    {
        var result = await Validator().ValidateAsync(new ExportAccrualReconciliationQuery { Year = 1, Format = "csv" });

        Assert.Equal("year", Assert.Single(result.Errors).PropertyName);
    }

    private ExportAccrualReconciliationQueryValidator Validator() => new(_harness.Ledger.FiscalYears, _harness.Ledger.Accounts);
}
