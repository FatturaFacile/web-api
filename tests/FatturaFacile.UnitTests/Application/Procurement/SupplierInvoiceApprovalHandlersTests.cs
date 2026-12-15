// <copyright file="SupplierInvoiceApprovalHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierInvoiceApprovalHandlersTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public SupplierInvoiceApprovalHandlersTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Get_ReturnsTheApprovalOfTheInvoice()
    {
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        var dto = await _harness.Send(new GetSupplierInvoiceApprovalQuery(invoice.Id));

        Assert.Equal(invoice.Id, dto.InvoiceId);
        Assert.NotNull(dto.Steps);
    }

    [Fact]
    public async Task Submit_KeepsTheCostCenter()
    {
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);
        var costCenter = Guid.NewGuid();
        PassiveInvoicesHarness.ForceApprovalStatus(invoice, PassiveInvoiceStatuses.ApprovalPending);

        var dto = await _harness.Send(new SubmitSupplierInvoiceApprovalCommand(invoice.Id, costCenter));

        Assert.Equal(costCenter, dto.CostCenterId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task UnknownInvoices_AreNotFound()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierInvoiceApprovalQuery(Guid.NewGuid())));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new SubmitSupplierInvoiceApprovalCommand(Guid.NewGuid(), null)));
    }

    [Fact]
    public async Task Handlers_RejectNullRequests()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetSupplierInvoiceApprovalQuery, SupplierInvoiceApprovalDto>().Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<SubmitSupplierInvoiceApprovalCommand, SupplierInvoiceApprovalDto>().Handle(null!, CancellationToken.None));
    }
}
