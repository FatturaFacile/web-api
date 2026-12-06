// <copyright file="DeleteSupplierContractCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DeleteSupplierContractCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RemovesTheContract()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var deleted = await _harness.Send(new DeleteSupplierContractCommand(contract.Id));

        Assert.True(deleted);
        Assert.Empty(_harness.Repository<SupplierContract>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AContractThatIsLockedIsForbidden()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetLocked(locked: true));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DeleteSupplierContractCommand(contract.Id)));

        Assert.Single(_harness.Repository<SupplierContract>().Items);
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteSupplierContractCommand(Guid.NewGuid())));
}
