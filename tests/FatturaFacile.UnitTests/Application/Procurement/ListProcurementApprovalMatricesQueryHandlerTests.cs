// <copyright file="ListProcurementApprovalMatricesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListProcurementApprovalMatricesQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheActiveProcurementMatricesOnly()
    {
        _ = _harness.AddMatrix("Orders", levels: [1]);
        _ = _harness.AddMatrix("Requisitions", ApprovalMatrixTargets.PurchaseRequisition, levels: [1]);
        _ = _harness.AddMatrix("Off", active: false);
        _ = _harness.AddMatrix("Invoices", ApprovalMatrixTargets.PassiveInvoice);

        var list = await _harness.Send(new ListProcurementApprovalMatricesQuery());

        Assert.Equal(["Orders", "Requisitions"], list.Select(m => m.Name));
        Assert.Equal(["purchase_order", "purchase_requisition"], list.Select(m => m.Target));
    }
}
