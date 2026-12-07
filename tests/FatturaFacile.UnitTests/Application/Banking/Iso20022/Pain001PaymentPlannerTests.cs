// <copyright file="Pain001PaymentPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class Pain001PaymentPlannerTests
{
    private readonly Pain001World _world = new();

    [Fact]
    public async Task Plan_BuildsOneTransferPerInvoiceInTheOrderOfTheRequest()
    {
        var supplier = _world.AddSupplier("Acme Srl");
        var first = _world.AddInvoice(supplier, "F-1", 122m);
        var second = _world.AddInvoice(supplier, "F/2", 50m);
        var bank = _world.AddBank();

        var plan = await _world.Planner.PlanAsync([second.Id, first.Id], bankAccountId: null, CancellationToken.None);

        Assert.Same(bank, plan.Debtor);
        Assert.Equal("EUR", plan.Currency);
        Assert.Equal([("F-2", 50m), ("F-1", 122m)], plan.Payments.Select(p => (p.EndToEndId, p.Amount)));
        Assert.Equal(("Acme Srl", Pain001World.SupplierIban, "Invoice F-1 of 2026-03-05"), (plan.Payments[1].CreditorName, plan.Payments[1].CreditorIban, plan.Payments[1].Remittance));
    }

    [Fact]
    public void PayableOf_SubtractsWhatWasPaidTheWithholdingAndTheSplitPaymentVat()
    {
        var supplier = _world.AddSupplier();

        Assert.Equal(70m, Pain001PaymentPlanner.PayableOf(_world.AddInvoice(supplier, total: 122m, paid: 22m, withholding: 20m, split: 10m)));
        Assert.Equal(0m, Pain001PaymentPlanner.PayableOf(_world.AddInvoice(supplier, total: 10m, withholding: 20m)));
    }

    [Fact]
    public void PayableOf_RejectsANullInvoice() =>
        Assert.Throws<ArgumentNullException>(() => Pain001PaymentPlanner.PayableOf(null!));

    [Fact]
    public async Task Plan_NormalisesTheSupplierIban()
    {
        var supplier = _world.AddSupplier(iban: "it60 x054 2811 1010 0000 0123 456");
        var invoice = _world.AddInvoice(supplier);
        _ = _world.AddBank();

        var plan = await _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None);

        Assert.Equal(Pain001World.SupplierIban, plan.Payments[0].CreditorIban);
    }

    [Fact]
    public async Task Plan_UsesAnInvoiceIdWhenTheNumberHasNoLettersOrDigits()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier(), "///");
        _ = _world.AddBank();

        var plan = await _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None);

        Assert.Equal(invoice.Id.ToString("N"), plan.Payments[0].EndToEndId);
    }

    [Fact]
    public async Task Plan_RefusesAnInvoiceWithNothingLeftToPay()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier(), total: 100m, paid: 100m);
        _ = _world.AddBank();

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None));

        Assert.Equal(Pain001PaymentPlanner.InvoiceNotPayableCode, error.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("IT00X0542811101000000123456")]
    public async Task Plan_RefusesASupplierWithoutAValidIban(string? iban)
    {
        var invoice = _world.AddInvoice(_world.AddSupplier(iban: iban));
        _ = _world.AddBank();

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None));

        Assert.Equal(Pain001PaymentPlanner.SupplierIbanMissingCode, error.Code);
    }

    [Fact]
    public async Task Plan_RefusesInvoicesInDifferentCurrencies()
    {
        var supplier = _world.AddSupplier();
        var eur = _world.AddInvoice(supplier, "F-1");
        var chf = _world.AddInvoice(supplier, "F-2", currency: "CHF");
        _ = _world.AddBank();

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Planner.PlanAsync([eur.Id, chf.Id], null, CancellationToken.None));

        Assert.Equal(Pain001PaymentPlanner.MixedCurrenciesCode, error.Code);
    }

    [Fact]
    public async Task Plan_DebitsTheRequestedAccount()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        _ = _world.AddBank(isDefault: true);
        var chosen = _world.AddBank(isDefault: false, iban: "DE89370400440532013000");

        var plan = await _world.Planner.PlanAsync([invoice.Id], chosen.Id, CancellationToken.None);

        Assert.Same(chosen, plan.Debtor);
    }

    [Fact]
    public async Task Plan_DebitsTheOnlyActiveAccountWhenNoneIsTheDefault()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        _ = _world.AddBank(isDefault: false, isActive: false);
        var only = _world.AddBank(isDefault: false, iban: "DE89370400440532013000");

        var plan = await _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None);

        Assert.Same(only, plan.Debtor);
    }

    [Fact]
    public async Task Plan_RefusesWhenThereIsNoAccountToDebit()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        _ = _world.AddBank(isDefault: false);
        _ = _world.AddBank(isDefault: false, iban: "DE89370400440532013000");

        var ambiguous = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Planner.PlanAsync([invoice.Id], Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(Pain001PaymentPlanner.DebtorAccountMissingCode, ambiguous.Code);
        Assert.Equal(Pain001PaymentPlanner.DebtorAccountMissingCode, unknown.Code);
    }

    [Fact]
    public async Task Plan_RefusesAnAccountInAnotherCurrency()
    {
        var invoice = _world.AddInvoice(_world.AddSupplier());
        _ = _world.AddBank(currency: "CHF");

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _world.Planner.PlanAsync([invoice.Id], null, CancellationToken.None));

        Assert.Equal(Pain001PaymentPlanner.DebtorCurrencyMismatchCode, error.Code);
    }

    [Fact]
    public Task Plan_RejectsNullIds() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _world.Planner.PlanAsync(null!, null, CancellationToken.None));
}
