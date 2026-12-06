// <copyright file="GetSupplierContractBalanceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierContractBalanceQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_WithoutCallOffOrdersShowsTheCeilingAndTheLines()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 0m, null));
        _ = _harness.AddContractLine(contract.Id, "Bolts");

        var balance = await _harness.Send(new GetSupplierContractBalanceQuery(contract.Id));

        Assert.Equal((contract.Id, "1000.00", "0.00", "1000.00"), (balance.ContractId, balance.CeilingAmount, balance.OrderedAmount, balance.RemainingCeiling));
        Assert.Equal("Bolts", Assert.Single(balance.Lines).Description);
    }

    [Fact]
    public async Task Handle_ReadsTheOrdersOfTheSourceAndTodayOfTheTenant()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(0m, 0m, 500m));
        var source = new Mock<IContractOrderSource>();
        _ = source.Setup(s => s.ListAsync(contract.Id, It.IsAny<CancellationToken>())).ReturnsAsync([new ContractOrderLine(null, 1m, 100m, 0m, 0m, 0m, 0m)]);
        _harness.Today = TestDays.Of("2026-12-15");
        var handler = new GetSupplierContractBalanceQueryHandler(_harness.Service<SupplierContractAccess>(), _harness.Repository<SupplierContractLine>(), source.Object, _harness.Calendar.Object);

        var balance = await handler.Handle(new GetSupplierContractBalanceQuery(contract.Id), CancellationToken.None);

        Assert.Equal(("100.00", "400.00"), (balance.OrderedAmount, balance.MinimumShortfall));
        Assert.Equal("minimum_at_risk", Assert.Single(balance.Alerts).Code);
    }

    [Fact]
    public async Task Handle_FailsForAMissingContract() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierContractBalanceQuery(Guid.NewGuid())));
}
