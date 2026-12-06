// <copyright file="DropshipmentServicesGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentServicesGuardTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Creator_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DropshipmentCreator>().CreateAsync(null!, CancellationToken.None));

    [Fact]
    public async Task OrderWriter_RefusesMissingArguments()
    {
        var sales = _harness.AddDropshipSalesOrder();
        var input = new DropshipmentInput();
        var address = new Dictionary<string, string>();
        var writer = _harness.Service<DropshipOrderWriter>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(null!, input, address, new DateOnly(2026, 12, 1), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(sales, null!, address, new DateOnly(2026, 12, 1), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(sales, input, null!, new DateOnly(2026, 12, 1), CancellationToken.None));
    }

    [Fact]
    public async Task DdtIssuer_RefusesMissingArguments()
    {
        var (dropship, order, _) = _harness.AddDropshipment();
        var issuer = _harness.Service<DropshipDdtIssuer>();
        var transport = new DropshipTransportInput();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => issuer.IssueAsync(null!, order, transport, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => issuer.IssueAsync(dropship, null!, transport, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => issuer.IssueAsync(dropship, order, null!, CancellationToken.None));
    }

    [Fact]
    public async Task DeliveryRecorder_RefusesMissingArguments()
    {
        var (dropship, order, _) = _harness.AddDropshipment();
        var recorder = _harness.Service<DropshipDeliveryRecorder>();
        var delivery = new DropshipDeliveryInput();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(null!, order, delivery, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(dropship, null!, delivery, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(dropship, order, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Store_RefusesAMissingDropshipment() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DropshipmentStore>().AddAsync(null!, CancellationToken.None));
}
