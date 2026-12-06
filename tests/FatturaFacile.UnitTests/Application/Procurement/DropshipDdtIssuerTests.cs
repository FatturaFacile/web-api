// <copyright file="DropshipDdtIssuerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipDdtIssuerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task IssueAsync_NumbersTheDocumentAndStoresItsPayload()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        await Issue(dropship, order, new DropshipTransportInput { Carrier = "DHL", Packages = 3 });

        Assert.StartsWith("PO-2026-", dropship.DdtNumber, StringComparison.Ordinal);
        Assert.Equal((DropshipStatuses.DdtIssued, _harness.Now), (dropship.Status, dropship.DdtIssuedAt));
        using var payload = JsonDocument.Parse(dropship.DdtPayload!);
        Assert.Equal("DHL", payload.RootElement.GetProperty("transport").GetProperty("carrier").GetString());
    }

    [Fact]
    public async Task IssueAsync_JournalsTheNumberOnTheOrder()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        await Issue(dropship, order, new DropshipTransportInput());

        var (_, id, name, payload) = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "dropship_ddt_issued", dropship.DdtNumber), (id, name, payload!["ddt_number"]));
    }

    [Fact]
    public async Task IssueAsync_WorksWithoutATenantRecord()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        await Issue(dropship, order, new DropshipTransportInput());

        Assert.NotNull(dropship.DdtNumber);
        Assert.Empty(_harness.Repository<FatturaFacile.Domain.Platform.Tenant>().Items);
    }

    [Fact]
    public async Task IssueAsync_RefusesMissingArguments()
    {
        var (dropship, order, _) = _harness.AddDropshipment();
        var issuer = _harness.Service<DropshipDdtIssuer>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => issuer.IssueAsync(null!, order, new DropshipTransportInput(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => issuer.IssueAsync(dropship, null!, new DropshipTransportInput(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => issuer.IssueAsync(dropship, order, null!, CancellationToken.None));
    }

    private Task Issue(PurchaseOrderDropship dropship, FatturaFacile.Domain.Purchases.PurchaseOrder order, DropshipTransportInput transport) =>
        _harness.Service<DropshipDdtIssuer>().IssueAsync(dropship, order, transport, CancellationToken.None);
}
