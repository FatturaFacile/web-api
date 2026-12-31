// <copyright file="TaxPaymentFlowValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.UnitTests.TaxPayments;

/// <summary>Tests the validators of the compilation, ravvedimento and Swiss requests.</summary>
public sealed class TaxPaymentFlowValidatorTests
{
    /// <summary>Empty requests report their required fields.</summary>
    [Fact]
    public void EmptyRequests_ReportRequiredFields()
    {
        Assert.Equal(["year", "period_type", "period", "sources"], new CompileTaxF24CommandValidator().Validate(new CompileTaxF24Command()).Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["original_tax_code", "original_tax_amount", "original_due_date", "planned_late_payment_date"],
            new SimulateTaxRavvedimentoQueryValidator().Validate(new SimulateTaxRavvedimentoQuery(new TaxRavvedimentoInput())).Errors.Select(e => e.PropertyName));
        Assert.Equal(["tax_year", "authority_level"], new SyncTaxSwissScheduleCommandValidator().Validate(new SyncTaxSwissScheduleCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["tax_year", "authority_level", "amount", "due_date", "payment_date"],
            new CalculateTaxSwissLateCostQueryValidator().Validate(new CalculateTaxSwissLateCostQuery()).Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["installment_id", "paid_amount", "payment_date"],
            new PayTaxSwissInstallmentCommandValidator().Validate(new PayTaxSwissInstallmentCommand()).Errors.Select(e => e.PropertyName));
        Assert.False(new AttachTaxSwissQrBillCommandValidator().Validate(new AttachTaxSwissQrBillCommand(Guid.Empty, Guid.Empty, null)).IsValid);
    }

    /// <summary>Values out of range are refused.</summary>
    [Fact]
    public void OutOfRangeValues_AreRefused()
    {
        var compile = new CompileTaxF24Command { Year = 2026, PeriodType = "quarter", Period = 5, Sources = ["x"], ModelType = "x" };
        var input = new TaxRavvedimentoInput
        {
            OriginalTaxCode = "6001",
            OriginalTaxAmount = 0,
            OriginalDueDate = new DateOnly(2026, 2, 1),
            PlannedLatePaymentDate = new DateOnly(2026, 2, 1),
            ReferenceYear = "26",
        };
        var list = new ListTaxSwissSchedulesQuery(GridRequest.Default, 1999, "x", "ZHH");
        var receipt = new ReconcileTaxF24Command { Receipt = new TreasuryUpload("a.exe", new byte[ReconcileTaxF24CommandValidator.MaxReceiptBytes + 1]) };
        var pain = new GenerateTaxSwissPain001Command { Version = "02", InstallmentIds = [], ExecutionDate = new DateOnly(2000, 1, 1) };

        Assert.Equal(["period", "sources.0", "model_type"], new CompileTaxF24CommandValidator().Validate(compile).Errors.Select(e => e.PropertyName));
        Assert.Equal(3, new StoreTaxRavvedimentoCommandValidator().Validate(new StoreTaxRavvedimentoCommand(input)).Errors.Count);
        Assert.Equal(3, new ApplyTaxRavvedimentoCommandValidator().Validate(new ApplyTaxRavvedimentoCommand(Guid.Empty, input)).Errors.Count);
        Assert.Equal(3, new ListTaxSwissSchedulesQueryValidator().Validate(list).Errors.Count);
        Assert.Equal(2, new ReconcileTaxF24CommandValidator().Validate(receipt).Errors.Count);
        Assert.Equal(3, new GenerateTaxSwissPain001CommandValidator(TimeProvider.System).Validate(pain).Errors.Count);
    }
}
