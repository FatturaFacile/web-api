// <copyright file="GetSrmDashboardQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSrmDashboardQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyPeriod() =>
        Assert.Empty(await _harness.ValidateAsync(new GetSrmDashboardQuery(new ProcurementPeriodInput())));

    [Fact]
    public async Task Validate_RejectsAnEndBeforeTheStart()
    {
        var errors = await _harness.ValidateAsync(new GetSrmDashboardQuery(new ProcurementPeriodInput { From = Opt.S("2026-06-01"), To = Opt.S("2026-05-01") }));

        Assert.Equal("The to field must be a date after or equal to from.", Assert.Single(errors["to"]));
    }
}
