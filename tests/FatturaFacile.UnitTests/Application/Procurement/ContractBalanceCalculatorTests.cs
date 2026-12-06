// <copyright file="ContractBalanceCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ContractBalanceCalculatorTests
{
    private static readonly DateOnly Early = TestDays.Of("2026-01-01");

    [Fact]
    public void Calculate_WithoutOrdersShowsTheCeilingAndNoAlerts()
    {
        var contract = Contract(total: 1000m);

        var balance = ContractBalanceCalculator.Calculate(contract, [], [], Early);

        Assert.Equal((contract.Id, "EUR", "active", "1000.00", "0.00", "0.00", "0.00"), (balance.ContractId, balance.Currency, balance.Status, balance.CeilingAmount, balance.OrderedAmount, balance.ReceivedAmount, balance.InvoicedAmount));
        Assert.Equal(("1000.00", "0.00", "80.00"), (balance.RemainingCeiling, balance.CeilingUsedPercent, balance.AlertThresholdPercent));
        Assert.Null(balance.MinimumSpendAmount);
        Assert.Null(balance.MinimumShortfall);
        Assert.Null(balance.MinimumReachedPercent);
        Assert.Empty(balance.Lines);
        Assert.Empty(balance.Alerts);
    }

    [Fact]
    public void Calculate_SumsOrderedReceivedAndInvoicedNetOfCancellationsAndReturns()
    {
        var contract = Contract(total: 1000m);
        var line = new SupplierContractLine(contract.Id, "Bolts", 10m, Early);
        ContractOrderLine[] orders =
        [
            Order(10m, 50m, line.Id, cancelled: 10m, received: 30m, returned: 5m, invoiced: 20m),
            Order(2m, 5m),
            Order(100m, 5m, cancelled: 8m, received: 2m, returned: 5m),
        ];

        var balance = ContractBalanceCalculator.Calculate(contract, [line], orders, Early);

        Assert.Equal(("410.00", "250.00", "200.00", "590.00", "41.00"), (balance.OrderedAmount, balance.ReceivedAmount, balance.InvoicedAmount, balance.RemainingCeiling, balance.CeilingUsedPercent));
        Assert.Equal("400.00", Assert.Single(balance.Lines).OrderedAmount);
    }

    [Theory]
    [InlineData(799, null)]
    [InlineData(800, "ceiling_near")]
    [InlineData(1000, "ceiling_near")]
    [InlineData(1001, "ceiling_exceeded")]
    public void Calculate_RaisesTheCeilingAlerts(int ordered, string? code)
    {
        var balance = ContractBalanceCalculator.Calculate(Contract(total: 1000m), [], [Order(1m, ordered)], Early);

        Assert.Equal(code is null ? [] : [code], balance.Alerts.Select(a => a.Code));
    }

    [Fact]
    public void Calculate_ACeilingAlertCarriesItsSeverity()
    {
        var near = ContractBalanceCalculator.Calculate(Contract(total: 1000m), [], [Order(1m, 900m)], Early);
        var exceeded = ContractBalanceCalculator.Calculate(Contract(total: 1000m), [], [Order(1m, 1200m)], Early);

        Assert.Equal(("ceiling_near", "warning"), (near.Alerts[0].Code, near.Alerts[0].Severity));
        Assert.Equal(("ceiling_exceeded", "critical"), (exceeded.Alerts[0].Code, exceeded.Alerts[0].Severity));
        Assert.Equal(("-200.00", "120.00"), (exceeded.RemainingCeiling, exceeded.CeilingUsedPercent));
    }

    [Fact]
    public void Calculate_WithoutACeilingThereIsNoRemainingOrPercent()
    {
        var balance = ContractBalanceCalculator.Calculate(Contract(total: 0m), [], [Order(1m, 5000m)], Early);

        Assert.Null(balance.RemainingCeiling);
        Assert.Null(balance.CeilingUsedPercent);
        Assert.Empty(balance.Alerts);
    }

    [Theory]
    [InlineData("2026-01-01", null)]
    [InlineData("2026-10-01", null)]
    [InlineData("2026-10-02", "minimum_at_risk")]
    [InlineData("2026-12-31", "minimum_at_risk")]
    [InlineData("2027-01-01", "minimum_not_met")]
    public void Calculate_RaisesTheMinimumSpendAlertsNearTheEnd(string asOf, string? code)
    {
        var contract = Contract(total: 0m, minimum: 500m);

        var balance = ContractBalanceCalculator.Calculate(contract, [], [Order(1m, 100m)], TestDays.Of(asOf));

        Assert.Equal(("500.00", "400.00", "20.00"), (balance.MinimumSpendAmount, balance.MinimumShortfall, balance.MinimumReachedPercent));
        Assert.Equal(code is null ? [] : [code], balance.Alerts.Select(a => a.Code));
    }

    [Fact]
    public void Calculate_AMinimumNotMetIsCriticalAndAtRiskIsAWarning()
    {
        var contract = Contract(total: 0m, minimum: 500m);

        var risk = ContractBalanceCalculator.Calculate(contract, [], [], TestDays.Of("2026-12-31"));
        var missed = ContractBalanceCalculator.Calculate(contract, [], [], TestDays.Of("2027-06-01"));

        Assert.Equal(("minimum_at_risk", "warning"), (risk.Alerts[0].Code, risk.Alerts[0].Severity));
        Assert.Equal(("minimum_not_met", "critical"), (missed.Alerts[0].Code, missed.Alerts[0].Severity));
    }

    [Fact]
    public void Calculate_AMinimumThatWasReachedHasNoShortfallOrAlert()
    {
        var contract = Contract(total: 0m, minimum: 100m);

        var balance = ContractBalanceCalculator.Calculate(contract, [], [Order(1m, 100m)], TestDays.Of("2026-12-31"));

        Assert.Equal(("0.00", "100.00"), (balance.MinimumShortfall, balance.MinimumReachedPercent));
        Assert.Empty(balance.Alerts);
    }

    [Fact]
    public void Calculate_AZeroMinimumHasNoReachedPercent()
    {
        var balance = ContractBalanceCalculator.Calculate(Contract(total: 0m, minimum: 0m), [], [], Early);

        Assert.Equal("0.00", balance.MinimumShortfall);
        Assert.Null(balance.MinimumReachedPercent);
    }

    [Fact]
    public void Calculate_ListsTheLinesByValidityWithTheirQuantities()
    {
        var contract = Contract(total: 0m);
        var later = new SupplierContractLine(contract.Id, "Later", 2m, TestDays.Of("2026-06-01"));
        var first = new SupplierContractLine(contract.Id, "First", 1.5m, Early);
        first.SetCommittedQuantity(100m);
        first.Release(30m);
        var over = new SupplierContractLine(contract.Id, "Over", 1m, TestDays.Of("2026-03-01"));
        over.SetCommittedQuantity(10m);
        over.Release(12m);

        var balance = ContractBalanceCalculator.Calculate(contract, [later, first, over], [], Early);

        Assert.Equal(["First", "Over", "Later"], balance.Lines.Select(l => l.Description));
        Assert.Equal(("1.5000", "100.0000", "30.0000", "70.0000", "0.00"), (balance.Lines[0].UnitPrice, balance.Lines[0].CommittedQuantity, balance.Lines[0].ReleasedQuantity, balance.Lines[0].RemainingQuantity, balance.Lines[0].OrderedAmount));
        Assert.Equal("0.0000", balance.Lines[1].RemainingQuantity);
        Assert.Null(balance.Lines[2].CommittedQuantity);
        Assert.Null(balance.Lines[2].RemainingQuantity);
        Assert.Equal("0.0000", balance.Lines[2].ReleasedQuantity);
    }

    [Fact]
    public void Calculate_RejectsMissingArguments()
    {
        var contract = Contract(total: 1m);

        Assert.Throws<ArgumentNullException>(() => ContractBalanceCalculator.Calculate(null!, [], [], Early));
        Assert.Throws<ArgumentNullException>(() => ContractBalanceCalculator.Calculate(contract, null!, [], Early));
        Assert.Throws<ArgumentNullException>(() => ContractBalanceCalculator.Calculate(contract, [], null!, Early));
    }

    private static SupplierContract Contract(decimal total, decimal? minimum = null)
    {
        var contract = new SupplierContract(Guid.NewGuid(), "C-1", "Blanket", SupplierContractTypes.Blanket, Early, TestDays.Of("2026-12-31"));
        contract.SetAmounts(total, 0m, minimum);
        contract.ChangeStatus(SupplierContractStatuses.Active);
        return contract;
    }

    private static ContractOrderLine Order(decimal price, decimal ordered, Guid? line = null, decimal cancelled = 0m, decimal received = 0m, decimal returned = 0m, decimal invoiced = 0m) =>
        new(line, price, ordered, cancelled, received, returned, invoiced);
}
