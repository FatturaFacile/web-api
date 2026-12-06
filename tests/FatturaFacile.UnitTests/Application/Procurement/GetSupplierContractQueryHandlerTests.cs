// <copyright file="GetSupplierContractQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierContractQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheContract()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var dto = await _harness.Send(new GetSupplierContractQuery(contract.Id));

        Assert.Equal((contract.Id, "C-1"), (dto.Id, dto.ContractNumber));
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierContractQuery(Guid.NewGuid())));
}
