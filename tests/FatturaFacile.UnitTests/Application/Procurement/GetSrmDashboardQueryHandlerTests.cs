// <copyright file="GetSrmDashboardQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSrmDashboardQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_DefaultsThePeriodToTheYearSoFar()
    {
        var dashboard = await _harness.Send(new GetSrmDashboardQuery(new ProcurementPeriodInput()));

        Assert.Equal(("2026-01-01", "2026-12-01"), (dashboard.Period.From, dashboard.Period.To));
        Assert.Equal((0, 0), (dashboard.Orders.Open, dashboard.Rfqs.Open));
    }

    [Fact]
    public async Task Handle_UsesThePeriodOfTheRequest()
    {
        var input = new ProcurementPeriodInput { From = new Optional<string?>("2026-03-01"), To = new Optional<string?>("2026-03-31") };

        var dashboard = await _harness.Send(new GetSrmDashboardQuery(input));

        Assert.Equal(("2026-03-01", "2026-03-31"), (dashboard.Period.From, dashboard.Period.To));
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetSrmDashboardQuery, SrmDashboardDto>().Handle(null!, CancellationToken.None));
}
