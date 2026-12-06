// <copyright file="FulfilmentContextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class FulfilmentContextTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void TenantId_IsTheCurrentTenant() => Assert.Equal(_harness.Tenant, _harness.Service<FulfilmentContext>().TenantId);

    [Fact]
    public void UtcNow_IsTheClockOfTheTenant()
    {
        _harness.Now = new DateTime(2026, 11, 5, 8, 30, 0, DateTimeKind.Utc);

        Assert.Equal(_harness.Now, _harness.Service<FulfilmentContext>().UtcNow);
    }

    [Fact]
    public void UserId_IsTheActingUser()
    {
        var context = _harness.Service<FulfilmentContext>();

        Assert.Equal(_harness.ActingUser, context.UserId);
    }

    [Fact]
    public void UserId_IsNullWithoutAnActingUser()
    {
        _harness.ActingUser = Guid.Empty;
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        Assert.Null(_harness.Service<FulfilmentContext>().UserId);
    }

    [Fact]
    public async Task TodayAsync_IsTheDayOfTheTenantCalendar()
    {
        _harness.Today = new DateOnly(2026, 3, 9);

        Assert.Equal(new DateOnly(2026, 3, 9), await _harness.Service<FulfilmentContext>().TodayAsync(CancellationToken.None));
    }

    [Fact]
    public async Task NextNumberAsync_ReturnsTheNumberOfTheSequenceForTheTypeAndYear()
    {
        var number = await _harness.Service<FulfilmentContext>().NextNumberAsync("goods_receipt", 2026, CancellationToken.None);

        Assert.Equal("PO-2026-0001", number);
        _harness.Sequence.Verify(s => s.NextAsync("goods_receipt", 2026, It.IsAny<CancellationToken>()), Times.Once);
    }
}
