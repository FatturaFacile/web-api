// <copyright file="InvoiceEmissionDetailsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoiceEmissionDetailsTests
{
    [Fact]
    public void FreezeExchangeRate_StoresTheRateItsSourceAndItsDate()
    {
        var invoice = Create();

        invoice.FreezeExchangeRate(1.0875m, "exchange_rate_service", new DateOnly(2026, 2, 27));

        Assert.Equal((1.0875m, "exchange_rate_service", new DateOnly(2026, 2, 27)), (invoice.ExchangeRate, invoice.ExchangeRateSource, invoice.ExchangeRateDate));
    }

    [Fact]
    public void FreezeExchangeRate_ANonPositiveRate_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().FreezeExchangeRate(0m, "document", new DateOnly(2026, 3, 1)));

    [Fact]
    public void LinkDeclaration_StoresAndClearsTheDeclaration()
    {
        var invoice = Create();
        var declaration = Guid.NewGuid();

        invoice.LinkDeclaration(declaration);
        Assert.Equal(declaration, invoice.DeclarationOfIntentId);

        invoice.LinkDeclaration(null);
        Assert.Null(invoice.DeclarationOfIntentId);
    }

    [Fact]
    public void Approve_MovesADraftToApproved_AndRefusesASecondApproval()
    {
        var invoice = Create();

        invoice.Approve();

        Assert.Equal(InvoiceStatuses.Approved, invoice.Status);
        Assert.Throws<BusinessRuleViolationException>(invoice.Approve);
    }

    [Fact]
    public void SetBankDetails_StoresTrimmedValues_AndClearsThemWhenEmpty()
    {
        var invoice = Create();

        invoice.SetBankDetails(" Bank ", " CH9300762011623852957 ");
        Assert.Equal(("Bank", "CH9300762011623852957"), (invoice.BankName, invoice.BankIban));

        invoice.SetBankDetails(null, " ");
        Assert.Null(invoice.BankName);
        Assert.Null(invoice.BankIban);
    }

    [Fact]
    public void SetBankDetails_TooLongValues_Throw()
    {
        var invoice = Create();

        Assert.ThrowsAny<ArgumentException>(() => invoice.SetBankDetails(new string('b', Invoice.ShortTextMaxLength + 1), null));
        Assert.ThrowsAny<ArgumentException>(() => invoice.SetBankDetails(null, new string('i', Invoice.BankIbanMaxLength + 1)));
    }

    private static Invoice Create() => new(Guid.CreateVersion7(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "EUR");
}
