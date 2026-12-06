// <copyright file="GetProcurementPriceVarianceQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetProcurementPriceVarianceQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAValidPeriod() =>
        Assert.Empty(await _harness.ValidateAsync(new GetProcurementPriceVarianceQuery(new ProcurementPeriodInput { From = Opt.S("2026-01-01"), To = Opt.S("2026-01-31") })));

    [Fact]
    public async Task Validate_RejectsAnInvalidDate()
    {
        var errors = await _harness.ValidateAsync(new GetProcurementPriceVarianceQuery(new ProcurementPeriodInput { To = Opt.S("yesterday") }));

        Assert.Contains("to", errors.Keys);
    }

    [Fact]
    public async Task Validate_RejectsCommentsThatAreTooLong()
    {
        var errors = await _harness.ValidateAsync(new GetProcurementPriceVarianceQuery(new ProcurementPeriodInput { Comments = Opt.S(new string('x', ProcurementLimits.CommentsMaxLength + 1)) }));

        Assert.Contains("comments", errors.Keys);
    }
}
