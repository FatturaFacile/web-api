// <copyright file="SupplierContractAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierContractAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Require_ReturnsTheContractAndFailsForAMissingOne()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);
        var access = _harness.Service<SupplierContractAccess>();

        var found = await access.RequireAsync(contract.Id, CancellationToken.None);

        Assert.Same(contract, found);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => access.RequireAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal("supplier_contract_not_found", error.Code);
    }

    [Fact]
    public async Task RequireEditable_RefusesALockedContract()
    {
        var supplier = _harness.AddSupplier();
        var open = _harness.AddContract(supplier.Id, "C-1");
        var locked = _harness.AddContract(supplier.Id, "C-2", configure: c => c.SetLocked(locked: true));
        var access = _harness.Service<SupplierContractAccess>();

        var found = await access.RequireEditableAsync(open.Id, CancellationToken.None);

        Assert.Same(open, found);
        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => access.RequireEditableAsync(locked.Id, CancellationToken.None));
        Assert.Equal("supplier_contract_locked", error.Code);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => access.RequireEditableAsync(Guid.NewGuid(), CancellationToken.None));
    }
}
