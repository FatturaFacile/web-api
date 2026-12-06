// <copyright file="GrIrMovementReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrMovementReaderTests : IDisposable
{
    private static readonly DateOnly End = new(2026, 11, 30);

    private readonly ProcurementHarness _harness = new();
    private readonly GrIrTestData _data;

    public GrIrMovementReaderTests()
    {
        _data = new GrIrTestData(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ReceivedAsync_SumsPerLineUpToTheDayAndOnlyForTheTenant()
    {
        var (order, line) = _data.AddLine();
        var (foreignOrder, foreignLine) = _data.AddLine(tenant: Guid.NewGuid());
        _data.Receive(order, line, new DateOnly(2026, 11, 2), 3m);
        _data.Receive(order, line, End, 4m);
        _data.Receive(order, line, new DateOnly(2026, 12, 1), 5m);
        _data.Receive(foreignOrder, foreignLine, End, 9m, tenant: foreignOrder.TenantId);

        var received = await Reader().ReceivedAsync(_data.TenantId, End, CancellationToken.None);

        Assert.Equal(7m, Assert.Single(received).Value);
        Assert.True(received.ContainsKey(line.Id));
    }

    [Fact]
    public async Task ReturnedAsync_SkipsCancelledLateAndUnrequestedLines()
    {
        var (order, line) = _data.AddLine();
        var (_, other) = _data.AddLine(order: order.Id);
        _ = _data.Return(order, line, new DateOnly(2026, 11, 5), 2m);
        _ = _data.Return(order, line, new DateOnly(2026, 11, 6), 1m, "cancelled");
        _ = _data.Return(order, line, new DateOnly(2026, 12, 6), 8m);
        _ = _data.Return(order, other, new DateOnly(2026, 11, 7), 6m);

        var returned = await Reader().ReturnedAsync(_data.TenantId, End, [line.Id], CancellationToken.None);

        Assert.Equal(2m, returned[line.Id]);
        Assert.False(returned.ContainsKey(other.Id));
    }

    private GrIrMovementReader Reader() =>
        new(
            _harness.Repository<FatturaFacile.Domain.Procurement.PurchaseReceipt>(),
            _harness.Repository<FatturaFacile.Domain.Procurement.PurchaseReceiptLine>(),
            _harness.Repository<FatturaFacile.Domain.Procurement.PurchaseReturn>(),
            _harness.Repository<FatturaFacile.Domain.Procurement.PurchaseReturnLine>(),
            new FakeQueryExecutor());
}
