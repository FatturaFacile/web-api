// <copyright file="GetProcurementSpendQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetProcurementSpendQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyPeriod() =>
        Assert.Empty(await _harness.ValidateAsync(new GetProcurementSpendQuery(new ProcurementPeriodInput())));

    [Fact]
    public async Task Validate_AcceptsEveryDimension()
    {
        foreach (var dimension in ProcurementPeriodInput.Dimensions)
        {
            Assert.Empty(await _harness.ValidateAsync(new GetProcurementSpendQuery(new ProcurementPeriodInput { Dimension = Opt.S(dimension) })));
        }
    }

    [Fact]
    public async Task Validate_RejectsADimensionOutsideTheList()
    {
        var errors = await _harness.ValidateAsync(new GetProcurementSpendQuery(new ProcurementPeriodInput { Dimension = Opt.S("region") }));

        Assert.Equal("The selected dimension is invalid.", Assert.Single(errors["dimension"]));
    }

    [Fact]
    public async Task Validate_RejectsADateThatIsNotYearMonthDay()
    {
        var errors = await _harness.ValidateAsync(new GetProcurementSpendQuery(new ProcurementPeriodInput { From = Opt.S("01/02/2026") }));

        Assert.Contains("from", errors.Keys);
    }

    [Fact]
    public async Task Validate_RejectsAnEndBeforeTheStart()
    {
        var errors = await _harness.ValidateAsync(new GetProcurementSpendQuery(new ProcurementPeriodInput { From = Opt.S("2026-06-01"), To = Opt.S("2026-05-01") }));

        Assert.Equal("The to field must be a date after or equal to from.", Assert.Single(errors["to"]));
    }
}
