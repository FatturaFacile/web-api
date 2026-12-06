// <copyright file="ListSupplierContractLinesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSupplierContractLinesQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheLinesOfTheContractByValidityStart()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, "C-1");
        var other = _harness.AddContract(supplier.Id, "C-2");
        _ = _harness.AddContractLine(contract.Id, "Later", validFrom: "2026-06-01");
        _ = _harness.AddContractLine(contract.Id, "First", validFrom: "2026-01-01");
        _ = _harness.AddContractLine(other.Id, "Foreign");

        var lines = await _harness.Send(new ListSupplierContractLinesQuery(contract.Id));

        Assert.Equal(["First", "Later"], lines.Select(l => l.Description));
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ListSupplierContractLinesQuery(Guid.NewGuid())));
}
