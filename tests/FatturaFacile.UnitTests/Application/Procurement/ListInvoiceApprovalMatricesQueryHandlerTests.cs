// <copyright file="ListInvoiceApprovalMatricesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListInvoiceApprovalMatricesQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheActiveInvoiceMatricesOnly()
    {
        _ = _harness.AddMatrix("Invoices", ApprovalMatrixTargets.PassiveInvoice, levels: [1]);
        _ = _harness.AddMatrix("Old", ApprovalMatrixTargets.PassiveInvoice, active: false);
        _ = _harness.AddMatrix("Orders");

        var list = await _harness.Send(new ListInvoiceApprovalMatricesQuery());

        var matrix = Assert.Single(list);
        Assert.Equal(("Invoices", 1), (matrix.Name, matrix.Tiers.Count));
    }
}
