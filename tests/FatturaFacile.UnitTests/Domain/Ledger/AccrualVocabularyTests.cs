// <copyright file="AccrualVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class AccrualVocabularyTests
{
    [Theory]
    [InlineData(AccrualTypes.AccruedRevenue, true)]
    [InlineData(AccrualTypes.AccruedExpense, true)]
    [InlineData(AccrualTypes.PrepaidExpense, true)]
    [InlineData(AccrualTypes.DeferredRevenue, true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void AccrualTypes_IsValid_KnowsTheFourTypes(string? value, bool expected) =>
        Assert.Equal(expected, AccrualTypes.IsValid(value));

    [Fact]
    public void AccrualTypes_SplitIntoAccrualsAndDeferrals()
    {
        Assert.True(AccrualTypes.IsAccrual(AccrualTypes.AccruedRevenue));
        Assert.True(AccrualTypes.IsAccrual(AccrualTypes.AccruedExpense));
        Assert.False(AccrualTypes.IsAccrual(AccrualTypes.PrepaidExpense));
        Assert.True(AccrualTypes.IsDeferral(AccrualTypes.PrepaidExpense));
        Assert.True(AccrualTypes.IsDeferral(AccrualTypes.DeferredRevenue));
        Assert.False(AccrualTypes.IsDeferral(null));
    }

    [Fact]
    public void AccrualTypes_DebitIncomeStatement_OnlyForExpenseAccrualsAndRevenueDeferrals()
    {
        Assert.True(AccrualTypes.DebitsIncomeStatement(AccrualTypes.AccruedExpense));
        Assert.True(AccrualTypes.DebitsIncomeStatement(AccrualTypes.DeferredRevenue));
        Assert.False(AccrualTypes.DebitsIncomeStatement(AccrualTypes.AccruedRevenue));
        Assert.False(AccrualTypes.DebitsIncomeStatement(AccrualTypes.PrepaidExpense));
    }

    [Fact]
    public void AccrualTypes_AccountTypes_FollowTheSideOfTheEntry()
    {
        Assert.Equal([LedgerAccountTypes.Revenue], AccrualTypes.IncomeAccountTypes(AccrualTypes.AccruedRevenue));
        Assert.Equal([LedgerAccountTypes.Revenue], AccrualTypes.IncomeAccountTypes(AccrualTypes.DeferredRevenue));
        Assert.Equal([LedgerAccountTypes.Expense, LedgerAccountTypes.Cogs], AccrualTypes.IncomeAccountTypes(AccrualTypes.PrepaidExpense));
        Assert.Equal([LedgerAccountTypes.Asset], AccrualTypes.BalanceAccountTypes(AccrualTypes.AccruedRevenue));
        Assert.Equal([LedgerAccountTypes.Asset], AccrualTypes.BalanceAccountTypes(AccrualTypes.PrepaidExpense));
        Assert.Equal([LedgerAccountTypes.Liability], AccrualTypes.BalanceAccountTypes(AccrualTypes.AccruedExpense));
        Assert.Equal([LedgerAccountTypes.Liability], AccrualTypes.BalanceAccountTypes(AccrualTypes.DeferredRevenue));
    }

    [Theory]
    [InlineData(AccrualSourceTypes.Manual, true)]
    [InlineData(AccrualSourceTypes.SalesInvoiceLine, true)]
    [InlineData(AccrualSourceTypes.PassiveInvoiceLine, true)]
    [InlineData(AccrualSourceTypes.JournalLine, true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void AccrualSourceTypes_IsValid_KnowsTheFourSources(string? value, bool expected) =>
        Assert.Equal(expected, AccrualSourceTypes.IsValid(value));

    [Theory]
    [InlineData(AccrualItemStatuses.Calculated, true)]
    [InlineData(AccrualItemStatuses.ClosingPosted, true)]
    [InlineData(AccrualItemStatuses.ReversalPosted, true)]
    [InlineData(AccrualItemStatuses.Posted, false)]
    [InlineData(AccrualItemStatuses.Reversed, false)]
    [InlineData(null, false)]
    public void AccrualItemStatuses_IsSchedule_OnlyForTheStatesOfAScheduleItem(string? value, bool expected) =>
        Assert.Equal(expected, AccrualItemStatuses.IsSchedule(value));

    [Theory]
    [InlineData(ReconciliationTypes.SubledgerAr, true)]
    [InlineData(ReconciliationTypes.SubledgerAp, true)]
    [InlineData(ReconciliationTypes.GrIr, true)]
    [InlineData(ReconciliationTypes.Inventory, true)]
    [InlineData(ReconciliationTypes.Project, true)]
    [InlineData("other", false)]
    [InlineData(null, false)]
    public void ReconciliationTypes_IsValid_KnowsTheFiveTypes(string? value, bool expected) =>
        Assert.Equal(expected, ReconciliationTypes.IsValid(value));
}
