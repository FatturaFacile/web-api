// <copyright file="DeleteProcurementApprovalMatrixCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeleteProcurementApprovalMatrixCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_DeactivatesAndRemovesTheMatrix()
    {
        var matrix = _harness.AddMatrix("Orders");

        var deleted = await _harness.Send(new DeleteProcurementApprovalMatrixCommand(matrix.Id));

        Assert.True(deleted);
        Assert.False(matrix.IsActive);
        Assert.Empty(_harness.Repository<ApprovalMatrix>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnInvoiceMatrixIsNotFoundHere()
    {
        var matrix = _harness.AddMatrix("Invoices", ApprovalMatrixTargets.PassiveInvoice);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteProcurementApprovalMatrixCommand(matrix.Id)));

        Assert.True(matrix.IsActive);
    }

    [Fact]
    public async Task Handle_FailsForAMissingMatrix() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteProcurementApprovalMatrixCommand(Guid.NewGuid())));
}
