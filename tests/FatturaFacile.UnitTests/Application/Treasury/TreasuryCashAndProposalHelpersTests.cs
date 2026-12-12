// <copyright file="TreasuryCashAndProposalHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.CashRegisters;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.PaymentProposals;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Treasury;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Treasury;

public sealed class TreasuryCashAndProposalHelpersTests
{
    private static readonly DateOnly Today = new(2026, 3, 10);

    [Fact]
    public void IbanOf_PrefersTheQrBill_ThenTheSupplierIbanThenItsQrIban()
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), "INV-1", Today);
        var withIban = Supplier("IT60 X054 2811 1010 0000 0123 456", "CH4431999123000889012");
        var onlyQr = Supplier(null, "CH44 3199 9123 0008 8901 2");
        var nothing = Supplier(null, null);
        var qrInvoice = new PassiveInvoice(Guid.NewGuid(), "INV-2", Today);
        qrInvoice.SetSource(null, "x.xml", null, "SPC\n0200\n1\nCH93 0076 2011 6238 5295 7\nS");
        var shortQr = new PassiveInvoice(Guid.NewGuid(), "INV-3", Today);
        shortQr.SetSource(null, "x.xml", null, "SPC\n0200");

        Assert.Equal("IT60X0542811101000000123456", PaymentProposalPlanner.IbanOf(invoice, withIban));
        Assert.Equal("CH4431999123000889012", PaymentProposalPlanner.IbanOf(invoice, onlyQr));
        Assert.Null(PaymentProposalPlanner.IbanOf(invoice, nothing));
        Assert.Null(PaymentProposalPlanner.IbanOf(invoice, null));
        Assert.Equal("CH9300762011623852957", PaymentProposalPlanner.IbanOf(qrInvoice, nothing));
        Assert.Equal("IT60X0542811101000000123456", PaymentProposalPlanner.IbanOf(shortQr, withIban));
        _ = Assert.Throws<ArgumentNullException>(() => PaymentProposalPlanner.IbanOf(null!, null));
    }

    [Fact]
    public void TreasuryRules_CheckDatesAndCurrencies()
    {
        var failures = new List<ValidationFailure>();

        TreasuryRules.NotAfter(failures, "movement_date", new Optional<DateOnly?>(Today.AddDays(1)), Today);
        TreasuryRules.NotAfter(failures, "movement_date", new Optional<DateOnly?>(Today), Today);
        TreasuryRules.NotAfter(failures, "movement_date", default, Today);
        TreasuryRules.NotBefore(failures, "execution_date", new Optional<DateOnly?>(Today.AddDays(-1)), Today);
        TreasuryRules.NotBefore(failures, "execution_date", new Optional<DateOnly?>(Today), Today);
        TreasuryRules.CurrencyCode(failures, "currency", new Optional<string?>("EU1"));
        TreasuryRules.CurrencyCode(failures, "currency", new Optional<string?>("EURO"));
        TreasuryRules.CurrencyCode(failures, "currency", new Optional<string?>("EUR"));
        TreasuryRules.CurrencyCode(failures, "currency", default);

        Assert.Equal(
            ["movement_date", "execution_date", "currency", "currency", "currency"],
            [.. failures.Select(f => f.PropertyName)]);
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryRules.NotAfter(null!, "x", default, Today));
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryRules.NotBefore(null!, "x", default, Today));
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryRules.CurrencyCode(null!, "x", default));
    }

    [Fact]
    public void TreasuryErrors_CarryTheirCodesAndFields()
    {
        Assert.Equal(TreasuryErrors.CashRegisterNotFoundCode, TreasuryErrors.CashRegisterNotFound().Code);
        Assert.Equal(TreasuryErrors.PaymentProposalNotFoundCode, TreasuryErrors.PaymentProposalNotFound().Code);
        Assert.Equal(("cash_register", TreasuryErrors.CashRegisterInactiveCode), (TreasuryErrors.CashRegisterInactive().Field, TreasuryErrors.CashRegisterInactive().Code));
        Assert.Contains("2026-03-10", TreasuryErrors.CashDayClosed(Today).Message, StringComparison.Ordinal);
        Assert.Equal("amount", TreasuryErrors.CashNotEnough().Field);
        Assert.Equal("closing_date", TreasuryErrors.CashClosingOutOfOrder().Field);
        Assert.Equal("due_until", TreasuryErrors.ProposalEmpty().Field);
        Assert.Contains("PP-1 is converted", TreasuryErrors.ProposalNotDraft("PP-1", "converted").Message, StringComparison.Ordinal);
        Assert.Equal("approver", TreasuryErrors.ProposalSelfApproval().Field);
        Assert.Equal("proposal", TreasuryErrors.ProposalChanged().Field);
        Assert.Equal(TreasuryErrors.KeyInProgressCode, TreasuryErrors.KeyInProgress().Code);
        Assert.Equal("gl_account_id", TreasuryErrors.LedgerAccountUnknown("x", "gl_account_id").Field);
        Assert.Equal("counted_balance", TreasuryErrors.ChargeAccountNotConfigured("s", "counted_balance").Field);
    }

    [Fact]
    public void Presenters_ShowTheEntities_AndRejectNull()
    {
        var register = new CashRegister("C", "Till", "EUR", Guid.NewGuid(), 5m);
        var movement = new CashMovement(register.Id, Today, "out", "cash", 1m, Guid.NewGuid(), "Pay", "R-1", "k");
        var closing = new CashClosing(register.Id, Today, 5m, 0m, 1m, 4m, 4m, null);
        var proposal = new PaymentProposal("PP-1", Guid.NewGuid(), "sepa_pain_001_it", Today, Today, true, "EUR", 10m, 0m, 1);
        var line = new PaymentProposalLine(proposal.Id, Guid.NewGuid(), Guid.NewGuid(), "due", Today, null, 10m, 0m, 10m);

        Assert.Equal(("C", 5m), (CashRegisterPresenter.Present(register).Code, CashRegisterPresenter.Present(register).CurrentBalance));
        Assert.Equal(("R-1", "out"), (CashRegisterPresenter.Present(movement).Reference, CashRegisterPresenter.Present(movement).Direction));
        Assert.Equal(0m, CashRegisterPresenter.Present(closing).Difference);
        Assert.Null(PaymentProposalPresenter.Present(proposal, null).Lines);
        Assert.Single(PaymentProposalPresenter.Present(proposal, [line]).Lines!);
        _ = Assert.Throws<ArgumentNullException>(() => CashRegisterPresenter.Present((CashRegister)null!));
        _ = Assert.Throws<ArgumentNullException>(() => CashRegisterPresenter.Present((CashMovement)null!));
        _ = Assert.Throws<ArgumentNullException>(() => CashRegisterPresenter.Present((CashClosing)null!));
        _ = Assert.Throws<ArgumentNullException>(() => PaymentProposalPresenter.Present(null!, null));
    }

    private static Contact Supplier(string? iban, string? qrIban)
    {
        var supplier = new Contact(ContactTypes.Supplier, "IT");
        supplier.SetBanking(iban, qrIban);
        return supplier;
    }
}
