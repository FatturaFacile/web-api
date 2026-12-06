// <copyright file="ListSupplierContractsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSupplierContractsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsByEndDateAscending()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddContract(supplier.Id, "LATE", end: "2027-12-31");
        _ = _harness.AddContract(supplier.Id, "SOON", end: "2026-06-30");

        var result = await _harness.Send(new ListSupplierContractsQuery(GridRequest.Default));

        Assert.Equal(["SOON", "LATE"], result.Page!.Items.Select(c => c.ContractNumber));
    }

    [Fact]
    public async Task Handle_FiltersBySupplierAndStatus()
    {
        var one = _harness.AddSupplier("S-1", "One");
        var two = _harness.AddSupplier("S-2", "Two");
        _ = _harness.AddContract(one.Id, "A", configure: c => c.ChangeStatus("active"));
        _ = _harness.AddContract(two.Id, "B");

        var bySupplier = await _harness.Send(new ListSupplierContractsQuery(GridRequest.Default, SupplierId: two.Id.ToString()));
        var byStatus = await _harness.Send(new ListSupplierContractsQuery(GridRequest.Default, Status: " active "));
        var invalid = await _harness.Send(new ListSupplierContractsQuery(GridRequest.Default, SupplierId: "nope"));
        var blank = await _harness.Send(new ListSupplierContractsQuery(GridRequest.Default, SupplierId: " ", Status: " "));

        Assert.Equal(["B"], bySupplier.Page!.Items.Select(c => c.ContractNumber));
        Assert.Equal(["A"], byStatus.Page!.Items.Select(c => c.ContractNumber));
        Assert.Empty(invalid.Page!.Items);
        Assert.Equal(2, blank.Page!.Items.Count);
    }
}
