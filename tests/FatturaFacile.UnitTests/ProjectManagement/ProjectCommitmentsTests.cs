// <copyright file="ProjectCommitmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>Tests the open purchase commitments of a project.</summary>
public sealed class ProjectCommitmentsTests
{
    private static readonly DateOnly Day = new(2026, 12, 1);

    [Fact]
    public async Task OpenAsync_SumsTheQuantityStillToReceiveOfTheOpenOrdersOfTheProject()
    {
        var project = new PrjProject { Currency = "EUR" };
        var open = Order(project.Id, PurchaseOrderStatus.Approved);
        var draft = Order(project.Id, PurchaseOrderStatus.Draft);
        var elsewhere = Order(Guid.NewGuid(), PurchaseOrderStatus.Approved);
        var first = new PurchaseOrderItem(open.Id, "Bolts", 10m, 5m, 22m);
        first.Receive(4m);
        var items = new InMemoryRepository<PurchaseOrderItem>(first, new PurchaseOrderItem(open.Id, "Nuts", 2m, 1.5m, 22m), new PurchaseOrderItem(draft.Id, "Draft", 100m, 1m, 22m), new PurchaseOrderItem(elsewhere.Id, "Else", 100m, 1m, 22m));

        var total = await Commitments(new InMemoryRepository<PurchaseOrder>(open, draft, elsewhere), items).OpenAsync(project, CancellationToken.None);

        Assert.Equal(33m, total);
    }

    [Fact]
    public async Task OpenAsync_IsZeroWhenNoOrderIsOpen_AndRefusesAMissingProject()
    {
        var project = new PrjProject();
        var cancelled = Order(project.Id, PurchaseOrderStatus.Cancelled);
        var commitments = Commitments(new InMemoryRepository<PurchaseOrder>(cancelled), new InMemoryRepository<PurchaseOrderItem>());

        Assert.Equal(0m, await commitments.OpenAsync(project, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => commitments.OpenAsync(null!, CancellationToken.None));
    }

    private static PurchaseOrder Order(Guid project, string status)
    {
        var order = new PurchaseOrder(Guid.NewGuid(), "PO-" + Guid.NewGuid().ToString("N")[..6], Day, "EUR");
        order.SetDimensions(null, null, null, project);
        if (!string.Equals(status, PurchaseOrderStatus.Draft, StringComparison.Ordinal))
        {
            order.ChangeStatus(status);
        }

        return order;
    }

    private static ProjectCommitments Commitments(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderItem> items)
    {
        var tenant = new Mock<ITenantProvider>();
        tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var rates = new LedgerRates(new InMemoryRepository<Tenant>(), tenant.Object, new InMemoryRepository<ExchangeRate>());
        return new ProjectCommitments(orders, items, rates);
    }
}
