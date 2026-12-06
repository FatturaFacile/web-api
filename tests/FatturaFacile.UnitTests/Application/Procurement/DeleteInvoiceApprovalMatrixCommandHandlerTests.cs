// <copyright file="DeleteInvoiceApprovalMatrixCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeleteInvoiceApprovalMatrixCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_OnlyDeactivatesTheMatrix()
    {
        var matrix = _harness.AddMatrix("Invoices", ApprovalMatrixTargets.PassiveInvoice);

        var deleted = await _harness.Send(new DeleteInvoiceApprovalMatrixCommand(matrix.Id));

        Assert.True(deleted);
        Assert.False(matrix.IsActive);
        Assert.Single(_harness.Repository<ApprovalMatrix>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AProcurementMatrixIsNotFoundHere()
    {
        var matrix = _harness.AddMatrix("Orders");

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteInvoiceApprovalMatrixCommand(matrix.Id)));

        Assert.True(matrix.IsActive);
    }
}
