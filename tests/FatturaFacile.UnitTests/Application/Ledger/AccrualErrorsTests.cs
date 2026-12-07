// <copyright file="AccrualErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualErrorsTests
{
    [Fact]
    public void Missing_IsA404WithItsCode()
    {
        var error = AccrualErrors.Missing();

        Assert.Equal((AccrualErrors.AccrualNotFound, "The accrual does not exist."), (error.Code, error.Message));
    }

    [Fact]
    public void ValidationErrors_AreKeyedByTheirField()
    {
        Assert.Contains("cutoff_date", AccrualErrors.CutoffOutsideCoverage().Errors.Keys);
        Assert.Equal(AccrualErrors.NothingToPostMessage, AccrualErrors.NothingToPost().Errors["total_amount"][0]);
        Assert.Contains("income_statement_account_id", AccrualErrors.IncomeAccountTypeError(AccrualTypes.PrepaidExpense, ["expense", "cogs"]).Errors.Keys);
        Assert.Contains("balance_sheet_account_id", AccrualErrors.BalanceAccountTypeError(AccrualTypes.PrepaidExpense, ["asset"]).Errors.Keys);
    }

    [Fact]
    public void Messages_NameTheTypeAndTheAccountTypesTheTypeAccepts()
    {
        Assert.Equal("For prepaid_expense the income statement account must be of type expense / cogs.", AccrualErrors.IncomeAccountType(AccrualTypes.PrepaidExpense, ["expense", "cogs"]));
        Assert.Equal("For prepaid_expense the balance sheet account must be of type asset.", AccrualErrors.BalanceAccountType(AccrualTypes.PrepaidExpense, ["asset"]));
        Assert.Equal("No income statement account resolved for [prepaid_expense].", AccrualErrors.MissingIncomeAccount(AccrualTypes.PrepaidExpense));
        Assert.Equal("Configure a default balance sheet account for [prepaid_expense] before generating closing entries.", AccrualErrors.MissingBalanceAccount(AccrualTypes.PrepaidExpense));
        Assert.Equal("Closing entry status [draft] is not posted.", AccrualErrors.ClosingNotPosted("draft"));
    }

    [Fact]
    public void MessageOf_ReadsTheFirstFieldMessageOfAValidationFailureAndTheMessageOfAnyOtherError()
    {
        var validation = new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["a"] = ["first", "second"], ["b"] = ["third"] });

        Assert.Equal("first", AccrualErrors.MessageOf(validation));
        Assert.Equal("The accrual does not exist.", AccrualErrors.MessageOf(AccrualErrors.Missing()));
    }

    [Fact]
    public void MessageOf_AValidationFailureWithoutFieldsFallsBackToItsMessage()
    {
        DomainException empty = new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal));

        Assert.Equal(empty.Message, AccrualErrors.MessageOf(empty));
        Assert.Throws<ArgumentNullException>(() => AccrualErrors.MessageOf(null!));
    }
}
