// <copyright file="SupplierContractTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierContractTests
{
    [Fact]
    public void New_TrimsTheTextsAndAppliesTheDefaults()
    {
        var supplier = Guid.NewGuid();

        var contract = new SupplierContract(supplier, " C-1 ", " Framework ", SupplierContractTypes.Blanket, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));

        Assert.Equal((supplier, "C-1", "Framework", "blanket"), (contract.SupplierId, contract.ContractNumber, contract.Title, contract.ContractType));
        Assert.Equal(("draft", "EUR", 80m, false, 0m, 0m), (contract.Status, contract.Currency, contract.AlertThresholdPercent, contract.IsLocked, contract.TotalCommittedAmount, contract.ConsumedAmount));
        Assert.Equal((false, 30), (contract.AutoRenew, contract.AlertDaysBefore));
        Assert.Null(contract.MinimumSpendAmount);
        Assert.Null(contract.NoticePeriodDays);
        Assert.Null(contract.RenewalTermMonths);
        Assert.Null(contract.NoticeDeadline);
        Assert.Null(contract.NoticeGivenAt);
    }

    [Fact]
    public void New_RejectsInvalidArguments()
    {
        var from = TestDays.Of("2026-01-01");
        var to = TestDays.Of("2026-12-31");

        Assert.Throws<ArgumentException>(() => new SupplierContract(Guid.Empty, "C", "T", SupplierContractTypes.Framework, from, to));
        Assert.Throws<ArgumentException>(() => new SupplierContract(Guid.NewGuid(), " ", "T", SupplierContractTypes.Framework, from, to));
        Assert.Throws<ArgumentException>(() => new SupplierContract(Guid.NewGuid(), "C", " ", SupplierContractTypes.Framework, from, to));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierContract(Guid.NewGuid(), "C", "T", "unknown", from, to));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierContract(Guid.NewGuid(), "C", "T", SupplierContractTypes.Framework, to, from));
    }

    [Fact]
    public void AssignTenantAndCompany_StampTheScope()
    {
        var contract = New();
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        contract.AssignTenant(tenant);
        contract.AssignCompany(company);

        Assert.Equal((tenant, company), (contract.TenantId, contract.CompanyId));
    }

    [Fact]
    public void Setters_ChangeTheIdentity()
    {
        var contract = New();

        contract.SetContractNumber(" C-2 ");
        contract.SetTitle(" Master ");
        contract.SetContractType(SupplierContractTypes.ServiceLevel);
        contract.SetPeriod(TestDays.Of("2027-01-01"), TestDays.Of("2027-06-30"));

        Assert.Equal(("C-2", "Master", "service_level"), (contract.ContractNumber, contract.Title, contract.ContractType));
        Assert.Equal((TestDays.Of("2027-01-01"), TestDays.Of("2027-06-30")), (contract.StartsAt, contract.EndsAt));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetContractType("other"));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetPeriod(TestDays.Of("2027-02-01"), TestDays.Of("2027-01-01")));
    }

    [Fact]
    public void SetAmounts_RoundsToTwoDecimalsAndRejectsNegatives()
    {
        var contract = New();

        contract.SetAmounts(1000.005m, 10.004m, 250.555m);

        Assert.Equal((1000.01m, 10m, 250.56m), (contract.TotalCommittedAmount, contract.ConsumedAmount, contract.MinimumSpendAmount));
        contract.SetAmounts(0m, 0m, null);
        Assert.Null(contract.MinimumSpendAmount);
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetAmounts(-1m, 0m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetAmounts(0m, -1m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetAmounts(0m, 0m, -1m));
    }

    [Fact]
    public void SetAlertThreshold_AcceptsOneToOneHundred()
    {
        var contract = New();

        contract.SetAlertThreshold(1m);
        var low = contract.AlertThresholdPercent;
        contract.SetAlertThreshold(100m);

        Assert.Equal((1m, 100m), (low, contract.AlertThresholdPercent));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetAlertThreshold(0.99m));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetAlertThreshold(100.01m));
    }

    [Fact]
    public void SetCurrency_NormalizesAndRejectsAWrongLength()
    {
        var contract = New();

        contract.SetCurrency(" chf ");

        Assert.Equal("CHF", contract.Currency);
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetCurrency("EU"));
        Assert.Throws<ArgumentException>(() => contract.SetCurrency(" "));
    }

    [Fact]
    public void SetTerms_StoresTheTermsAndValidatesTheIncoterm()
    {
        var contract = New();

        contract.SetTerms(" NET30 ", "EXW");
        var stored = (contract.PaymentTermsCode, contract.Incoterms);
        contract.SetTerms(null, null);

        Assert.Equal(("NET30", "EXW"), stored);
        Assert.Equal((null, null), (contract.PaymentTermsCode, contract.Incoterms));
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.SetTerms(null, "XXX"));
    }

    [Fact]
    public void ChangeStatus_AcceptsKnownStatusesOnly()
    {
        var contract = New();

        contract.ChangeStatus(SupplierContractStatuses.Active);

        Assert.Equal("active", contract.Status);
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.ChangeStatus("gone"));
    }

    [Fact]
    public void SetLocked_TogglesTheWorkflowLock()
    {
        var contract = New();

        contract.SetLocked(locked: true);

        Assert.True(contract.IsLocked);
    }

    [Theory]
    [InlineData("2025-12-31", false)]
    [InlineData("2026-01-01", true)]
    [InlineData("2026-12-31", true)]
    [InlineData("2027-01-01", false)]
    public void CoversDay_ChecksTheValidityInclusively(string day, bool expected) =>
        Assert.Equal(expected, New().CoversDay(TestDays.Of(day)));

    [Fact]
    public void Consume_AddsToTheConsumedAmount()
    {
        var contract = New();

        contract.Consume(10.005m);
        contract.Consume(5m);

        Assert.Equal(15.01m, contract.ConsumedAmount);
        Assert.Throws<ArgumentOutOfRangeException>(() => contract.Consume(-1m));
    }

    private static SupplierContract New() =>
        new(Guid.NewGuid(), " C-1 ", " Framework ", SupplierContractTypes.Blanket, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));
}
