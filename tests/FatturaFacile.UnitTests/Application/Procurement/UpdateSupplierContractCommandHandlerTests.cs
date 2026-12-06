// <copyright file="UpdateSupplierContractCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class UpdateSupplierContractCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatWereSent()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var dto = await _harness.Send(new UpdateSupplierContractCommand(contract.Id, new SupplierContractInput { Title = Opt.S("Renamed"), Status = Opt.S("active"), TotalCommittedAmount = ProcurementOpt.M(500m) }));

        Assert.Equal(("C-1", "Renamed", "active", 500m, supplier.Id), (dto.ContractNumber, dto.Title, dto.Status, dto.TotalCommittedAmount, dto.SupplierId));
    }

    [Fact]
    public async Task Handle_AContractThatIsLockedIsForbidden()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetLocked(locked: true));

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new UpdateSupplierContractCommand(contract.Id, new SupplierContractInput { Title = Opt.S("X") })));

        Assert.Equal("supplier_contract_locked", error.Code);
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateSupplierContractCommand(Guid.NewGuid(), new SupplierContractInput())));
}
