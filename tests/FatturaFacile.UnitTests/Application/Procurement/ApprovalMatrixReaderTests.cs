// <copyright file="ApprovalMatrixReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApprovalMatrixReaderTests : IDisposable
{
    private static readonly string[] OrderTypes = [@"Modules\Procurement\Models\PurchaseOrder"];

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Active_ReturnsTheActiveMatricesOfTheTypesByNameWithTheirLevelsInOrder()
    {
        var center = Guid.NewGuid();
        _ = _harness.AddMatrix("Zeta", levels: [2, 1]);
        _ = _harness.AddMatrix("Alpha", costCenter: center, levels: [1]);
        _ = _harness.AddMatrix("Inactive", active: false, levels: [1]);
        _ = _harness.AddMatrix("Invoice", ApprovalMatrixTargets.PassiveInvoice, levels: [1]);
        var reader = _harness.Service<ApprovalMatrixReader>();

        var views = await reader.ActiveAsync(OrderTypes, CancellationToken.None);

        Assert.Equal(["Alpha", "Zeta"], views.Select(v => v.Matrix.Name));
        Assert.Equal((center, null), (views[0].CostCenterId, views[1].CostCenterId));
        Assert.Equal([1, 2], views[1].Tiers.Select(t => t.TierLevel));
    }

    [Fact]
    public async Task Active_WithoutMatricesIsEmpty()
    {
        var reader = _harness.Service<ApprovalMatrixReader>();

        var views = await reader.ActiveAsync(OrderTypes, CancellationToken.None);

        Assert.Empty(views);
    }

    [Fact]
    public async Task Require_ReturnsAMatrixOfTheTypeAndFailsOtherwise()
    {
        var order = _harness.AddMatrix("Orders");
        var invoice = _harness.AddMatrix("Invoices", ApprovalMatrixTargets.PassiveInvoice);
        var reader = _harness.Service<ApprovalMatrixReader>();

        var found = await reader.RequireAsync(order.Id, OrderTypes, CancellationToken.None);

        Assert.Same(order, found);
        var wrongType = await Assert.ThrowsAsync<EntityNotFoundException>(() => reader.RequireAsync(invoice.Id, OrderTypes, CancellationToken.None));
        Assert.Equal("approval_matrix_not_found", wrongType.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => reader.RequireAsync(Guid.NewGuid(), OrderTypes, CancellationToken.None));
    }

    [Fact]
    public async Task Reader_RejectsMissingTypes()
    {
        var reader = _harness.Service<ApprovalMatrixReader>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.ActiveAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.RequireAsync(Guid.NewGuid(), null!, CancellationToken.None));
    }
}
