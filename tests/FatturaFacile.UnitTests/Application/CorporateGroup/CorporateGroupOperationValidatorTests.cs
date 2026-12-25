// <copyright file="CorporateGroupOperationValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Domain.CorporateGroup;

namespace FatturaFacile.UnitTests.Application.CorporateGroup;

public sealed class CorporateGroupOperationValidatorTests
{
    [Fact]
    public void Record_AcceptsAValidOperation() =>
        Assert.True(new RecordIntercompanyTransactionCommandValidator().Validate(Valid()).IsValid);

    [Fact]
    public void Record_RefusesBadValues()
    {
        var company = Guid.NewGuid();
        var command = Valid() with
        {
            SellerCompanyId = company,
            BuyerCompanyId = company,
            TransactionType = "gift",
            TransactionDate = null,
            Currency = "EURO",
            NetAmount = 0m,
            TaxAmount = -1m,
            Lines = [new CorporateIntercompanyDocumentLine(string.Empty, 0m, -1m)],
        };

        var errors = new RecordIntercompanyTransactionCommandValidator().Validate(command).Errors;

        Assert.True(errors.Count >= 9);
    }

    [Fact]
    public void Run_RefusesAPeriodThatEndsBeforeItStarts_AndRatesThatAreNotPositive()
    {
        var command = new RunConsolidationCommand
        {
            PeriodStart = new DateOnly(2026, 2, 1),
            PeriodEnd = new DateOnly(2026, 1, 1),
            ExchangeRates = new Dictionary<string, decimal> { ["CHF"] = 0m },
        };

        Assert.Equal(2, new RunConsolidationCommandValidator().Validate(command).Errors.Count);
    }

    [Fact]
    public void Cancel_LimitsTheReason() =>
        Assert.False(new CancelIntercompanyTransactionCommandValidator().Validate(new CancelIntercompanyTransactionCommand { Reason = new string('x', 256) }).IsValid);

    private static RecordIntercompanyTransactionCommand Valid() => new()
    {
        SellerCompanyId = Guid.NewGuid(),
        BuyerCompanyId = Guid.NewGuid(),
        TransactionDate = new DateOnly(2026, 3, 10),
        NetAmount = 10m,
    };
}
