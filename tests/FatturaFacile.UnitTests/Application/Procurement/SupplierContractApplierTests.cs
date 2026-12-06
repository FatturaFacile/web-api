// <copyright file="SupplierContractApplierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierContractApplierTests
{
    [Fact]
    public void Apply_CopiesEveryFieldThatWasSent()
    {
        var contract = New();
        var input = new SupplierContractInput
        {
            ContractNumber = Opt.S(" C-2 "),
            Title = Opt.S(" Master "),
            ContractType = Opt.S("service_level"),
            Status = Opt.S("active"),
            StartsAt = ProcurementOpt.Day("2027-01-01"),
            EndsAt = ProcurementOpt.Day("2027-12-31"),
            TotalCommittedAmount = ProcurementOpt.M(5000m),
            ConsumedAmount = ProcurementOpt.M(10m),
            MinimumSpendAmount = ProcurementOpt.M(1000m),
            AlertThresholdPercent = ProcurementOpt.M(90m),
            Currency = Opt.S("chf"),
            PaymentTermsCode = Opt.S("NET60"),
            Incoterms = Opt.S("DAP"),
        };

        SupplierContractApplier.Apply(contract, input);

        Assert.Equal(("C-2", "Master", "service_level", "active"), (contract.ContractNumber, contract.Title, contract.ContractType, contract.Status));
        Assert.Equal((TestDays.Of("2027-01-01"), TestDays.Of("2027-12-31"), 5000m, 10m, 1000m, 90m), (contract.StartsAt, contract.EndsAt, contract.TotalCommittedAmount, contract.ConsumedAmount, contract.MinimumSpendAmount, contract.AlertThresholdPercent));
        Assert.Equal(("CHF", "NET60", "DAP"), (contract.Currency, contract.PaymentTermsCode, contract.Incoterms));
    }

    [Fact]
    public void Apply_LeavesAbsentFieldsAlone()
    {
        var contract = New();
        contract.SetAmounts(100m, 5m, 50m);
        contract.SetTerms("NET30", "EXW");

        SupplierContractApplier.Apply(contract, new SupplierContractInput());

        Assert.Equal(("C-1", "draft", 100m, 5m, 50m, "NET30", "EXW"), (contract.ContractNumber, contract.Status, contract.TotalCommittedAmount, contract.ConsumedAmount, contract.MinimumSpendAmount, contract.PaymentTermsCode, contract.Incoterms));
    }

    [Fact]
    public void Apply_ChangesOneSideOfThePeriodAtATime()
    {
        var contract = New();

        SupplierContractApplier.Apply(contract, new SupplierContractInput { EndsAt = ProcurementOpt.Day("2026-06-30") });
        var afterEnd = (contract.StartsAt, contract.EndsAt);
        SupplierContractApplier.Apply(contract, new SupplierContractInput { StartsAt = ProcurementOpt.Day("2026-02-01") });

        Assert.Equal((TestDays.Of("2026-01-01"), TestDays.Of("2026-06-30")), afterEnd);
        Assert.Equal((TestDays.Of("2026-02-01"), TestDays.Of("2026-06-30")), (contract.StartsAt, contract.EndsAt));
    }

    [Fact]
    public void Apply_AnExplicitNullResetsTheColumnsThatAlwaysHaveAValue()
    {
        var contract = New();
        contract.SetAmounts(100m, 5m, 50m);
        contract.SetAlertThreshold(90m);
        contract.SetCurrency("CHF");
        contract.ChangeStatus("active");
        contract.SetTerms("NET30", "EXW");
        var input = new SupplierContractInput
        {
            TotalCommittedAmount = ProcurementOpt.M(null),
            ConsumedAmount = ProcurementOpt.M(null),
            MinimumSpendAmount = ProcurementOpt.M(null),
            AlertThresholdPercent = ProcurementOpt.M(null),
            Currency = Opt.S(null),
            Status = Opt.S(null),
            PaymentTermsCode = Opt.S(null),
            Incoterms = Opt.S(null),
        };

        SupplierContractApplier.Apply(contract, input);

        Assert.Equal((0m, 0m, 80m, "EUR", "draft"), (contract.TotalCommittedAmount, contract.ConsumedAmount, contract.AlertThresholdPercent, contract.Currency, contract.Status));
        Assert.Null(contract.MinimumSpendAmount);
        Assert.Null(contract.PaymentTermsCode);
        Assert.Null(contract.Incoterms);
    }

    [Fact]
    public void Apply_ChangesOneOfTheTwoTermsAndKeepsTheOther()
    {
        var contract = New();
        contract.SetTerms("NET30", "EXW");

        SupplierContractApplier.Apply(contract, new SupplierContractInput { Incoterms = Opt.S("DAP") });

        Assert.Equal(("NET30", "DAP"), (contract.PaymentTermsCode, contract.Incoterms));
    }

    [Fact]
    public void Apply_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SupplierContractApplier.Apply(null!, new SupplierContractInput()));
        Assert.Throws<ArgumentNullException>(() => SupplierContractApplier.Apply(New(), null!));
    }

    private static SupplierContract New() =>
        new(Guid.NewGuid(), "C-1", "Master", SupplierContractTypes.Framework, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));
}
