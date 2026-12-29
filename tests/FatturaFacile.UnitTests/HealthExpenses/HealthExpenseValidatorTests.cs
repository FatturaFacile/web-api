// <copyright file="HealthExpenseValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HealthExpenses;

namespace FatturaFacile.UnitTests.HealthExpenses;

/// <summary>Tests of the health expense validators.</summary>
public sealed class HealthExpenseValidatorTests
{
    private static FlagHealthExpenseCommand Valid => new()
    {
        DocumentType = "invoice",
        DocumentId = Guid.CreateVersion7(),
        ExpenseType = "SV",
        PaymentDate = new DateOnly(2026, 3, 1),
        PatientFiscalCode = "VRDLGU70A01H501X",
        PaymentTraceable = true,
    };

    [Fact]
    public void Flag_AcceptsACompleteCommand_AndAnOppositionWithoutCode()
    {
        var validator = new FlagHealthExpenseCommandValidator();

        Assert.True(validator.Validate(Valid).IsValid);
        Assert.True(validator.Validate(Valid with { PatientFiscalCode = null, PatientOpposition = true }).IsValid);
    }

    [Fact]
    public void Flag_NamesEveryMissingField()
    {
        var result = new FlagHealthExpenseCommandValidator().Validate(new FlagHealthExpenseCommand());

        Assert.Equal(
            ["document_id", "document_type", "expense_type", "patient_fiscal_code", "payment_date", "payment_traceable"],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(0.001, false)]
    [InlineData(0.01, true)]
    [InlineData(99999.99, true)]
    [InlineData(100000, false)]
    public void Flag_BoundsTheAmount(double amount, bool valid)
    {
        var result = new FlagHealthExpenseCommandValidator().Validate(Valid with { Amount = Math.Round((decimal)amount, 8, MidpointRounding.ToEven) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Flag_RefusesARateOutOfRange_OrWithANature()
    {
        var validator = new FlagHealthExpenseCommandValidator();

        Assert.Equal("tax_rate", Assert.Single(validator.Validate(Valid with { TaxRate = 100m }).Errors).PropertyName);
        Assert.Equal("tax_rate", Assert.Single(validator.Validate(Valid with { TaxRate = 22m, VatNature = "N4" }).Errors).PropertyName);
    }

    [Fact]
    public void Flag_NeverRepeatsThePatientCodeInItsMessages()
    {
        var result = new FlagHealthExpenseCommandValidator().Validate(Valid with { PatientFiscalCode = "SECRET-CODE" });

        Assert.DoesNotContain("SECRET-CODE", Assert.Single(result.Errors).ErrorMessage, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(2013, false)]
    [InlineData(2014, true)]
    [InlineData(2101, false)]
    public void Year_IsRequiredAndBounded(int? year, bool valid)
    {
        Assert.Equal(valid, new SummarizeHealthExpensesQueryValidator().Validate(new SummarizeHealthExpensesQuery(year)).IsValid);
        Assert.Equal(valid, new ExportHealthExpensesQueryValidator().Validate(new ExportHealthExpensesQuery(year, "csv")).IsValid);
    }
}
