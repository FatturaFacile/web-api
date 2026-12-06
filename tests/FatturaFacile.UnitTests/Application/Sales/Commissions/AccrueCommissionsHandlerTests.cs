// <copyright file="AccrueCommissionsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class AccrueCommissionsHandlerTests
{
    private static readonly DateOnly Day = new(2026, 1, 15);

    private readonly CommissionsHarness _kit = new();

    [Fact]
    public async Task Accrue_CreatesACommissionForEachInvoiceWithAnAgent()
    {
        var rita = _kit.AddRepresentative(10m);
        var user = Guid.NewGuid();
        var bruno = _kit.AddRepresentative(5m, user: user);
        var direct = _kit.AddInvoice(Day, 1000m, rita.Id, number: "INV-1");
        var viaOrder = _kit.AddInvoice(Day, 400m, order: _kit.AddOrder(rita.Id).Id, number: "INV-2");
        var viaUser = _kit.AddInvoice(Day, 200m, user, number: "INV-3");
        var noAgent = _kit.AddInvoice(Day, 999m, number: "INV-4");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal((3, 0), (result.Accrued, result.SkippedForeignCurrency));
        var byInvoice = _kit.Commissions.Added.ToDictionary(c => c.InvoiceId!.Value);
        Assert.Equal((rita.Id, 1000m, 10m, 100m, SalesCommission.StatusAccrued), (byInvoice[direct.Id].SalesRepresentativeId, byInvoice[direct.Id].BaseAmount, byInvoice[direct.Id].CommissionRate, byInvoice[direct.Id].CommissionAmount, byInvoice[direct.Id].Status));
        Assert.Equal((rita.Id, 40m), (byInvoice[viaOrder.Id].SalesRepresentativeId, byInvoice[viaOrder.Id].CommissionAmount));
        Assert.Equal((bruno.Id, 10m), (byInvoice[viaUser.Id].SalesRepresentativeId, byInvoice[viaUser.Id].CommissionAmount));
        Assert.DoesNotContain(noAgent.Id, byInvoice.Keys);
        Assert.All(_kit.Commissions.Added, c => Assert.Equal(_kit.TenantId, c.TenantId));
        _kit.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Accrue_CreditNotesGiveANegativeCommission_FromTheAgentOfTheOriginalInvoice()
    {
        var rita = _kit.AddRepresentative(10m);
        var original = _kit.AddInvoice(Day, 1000m, rita.Id, number: "INV-1");
        var positive = _kit.AddInvoice(Day, 200m, type: InvoiceTypes.CreditNote, original: original.Id, number: "CN-1");
        var negative = _kit.AddInvoice(Day, -50m, rita.Id, type: InvoiceTypes.CreditNote, number: "CN-2");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal(3, result.Accrued);
        var byInvoice = _kit.Commissions.Added.ToDictionary(c => c.InvoiceId!.Value);
        Assert.Equal((-200m, -20m), (byInvoice[positive.Id].BaseAmount, byInvoice[positive.Id].CommissionAmount));
        Assert.Equal((-50m, -5m), (byInvoice[negative.Id].BaseAmount, byInvoice[negative.Id].CommissionAmount));
    }

    [Fact]
    public async Task Accrue_ReadsTheOrderAgentOfTheOriginalInvoiceOfACreditNote()
    {
        var rita = _kit.AddRepresentative(10m);
        var original = _kit.AddInvoice(Day.AddMonths(-3), 1000m, order: _kit.AddOrder(rita.Id).Id, number: "INV-1");
        var note = _kit.AddInvoice(Day, 100m, type: InvoiceTypes.CreditNote, original: original.Id, number: "CN-1");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal(1, result.Accrued);
        Assert.Equal(note.Id, Assert.Single(_kit.Commissions.Added).InvoiceId);
    }

    [Fact]
    public async Task Accrue_LeavesOutWhatIsNotIssuedInThePeriod()
    {
        var rita = _kit.AddRepresentative(10m);
        _ = _kit.AddInvoice(Day.AddMonths(-2), 100m, rita.Id, number: "INV-OLD");
        _ = _kit.AddInvoice(Day, 100m, rita.Id, type: InvoiceTypes.Proforma, number: "PRO-1", issue: false);
        _ = _kit.AddInvoice(Day, 100m, rita.Id, number: "DRAFT-1", issue: false);
        var cancelled = _kit.AddInvoice(Day, 100m, rita.Id, number: "INV-C");
        CommissionsHarness.SetStatus(cancelled, "cancelled");
        var voided = _kit.AddInvoice(Day, 100m, rita.Id, number: "INV-V");
        CommissionsHarness.SetStatus(voided, "void");
        var olderDraft = _kit.AddInvoice(Day, 300m, rita.Id, number: "INV-D", issue: false);

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal(1, result.Accrued);
        Assert.Equal(olderDraft.Id, Assert.Single(_kit.Commissions.Added).InvoiceId);
    }

    [Fact]
    public async Task Accrue_SkipsAndCountsTheInvoicesInAnotherCurrency()
    {
        var rita = _kit.AddRepresentative(10m);
        _ = _kit.AddInvoice(Day, 100m, rita.Id, currency: "USD", number: "INV-1");
        _ = _kit.AddInvoice(Day, 100m, rita.Id, currency: "CHF", number: "INV-2");
        _ = _kit.AddInvoice(Day, 100m, currency: "USD", number: "INV-3");
        _ = _kit.AddInvoice(Day, 100m, rita.Id, number: "INV-4");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal((1, 2), (result.Accrued, result.SkippedForeignCurrency));
    }

    [Fact]
    public async Task Accrue_UsesTheAccountingCurrencyOfTheTenant()
    {
        var tenant = new Tenant("Tenant", "Tenant SA", "CH", "CHF");
        _kit.Accounting.Items.Add(tenant);
        _kit.Memberships.Items.Add(new TenantMembership(tenant.Id, _kit.UserId, TenantRoles.Owner));
        _kit.Tenants.SetupGet(t => t.TenantId).Returns(tenant.Id);
        var rita = _kit.AddRepresentative(10m);
        _ = _kit.AddInvoice(Day, 100m, rita.Id, currency: "CHF", number: "INV-1");
        _ = _kit.AddInvoice(Day, 100m, rita.Id, currency: "EUR", number: "INV-2");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal((1, 1), (result.Accrued, result.SkippedForeignCurrency));
    }

    [Fact]
    public async Task Accrue_IsIdempotent()
    {
        var rita = _kit.AddRepresentative(10m);
        var invoice = _kit.AddInvoice(Day, 1000m, rita.Id);
        _ = _kit.AddCommission(rita.Id, invoice);
        _ = _kit.AddInvoice(Day, 100m, rita.Id, currency: "USD", number: "INV-2");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal((0, 1), (result.Accrued, result.SkippedForeignCurrency));
        Assert.Empty(_kit.Commissions.Added);
    }

    [Fact]
    public async Task Accrue_WithoutInvoices_CreatesNothing()
    {
        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal((0, 0), (result.Accrued, result.SkippedForeignCurrency));
    }

    [Fact]
    public async Task Accrue_ReadsTheAgentAsARepresentativeBeforeAsAUser()
    {
        var other = Guid.NewGuid();
        var first = _kit.AddRepresentative(10m);
        var second = _kit.AddRepresentative(20m, user: first.Id);
        _ = _kit.AddInvoice(Day, 100m, first.Id, number: "INV-1");
        _ = _kit.AddInvoice(Day, 100m, other, number: "INV-2");

        var result = await Handler().Handle(Period(), CancellationToken.None);

        Assert.Equal(1, result.Accrued);
        Assert.Equal(first.Id, Assert.Single(_kit.Commissions.Added).SalesRepresentativeId);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task Accrue_NeedsACommissionManager()
    {
        var kit = new CommissionsHarness("member");

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler(kit).Handle(Period(), CancellationToken.None));
    }

    [Fact]
    public async Task Accrue_NullRequest_Throws() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static AccrueCommissionsCommand Period() => new()
    {
        From = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        To = new Optional<DateOnly?>(new DateOnly(2026, 1, 31)),
    };

    private AccrueCommissionsCommandHandler Handler(CommissionsHarness? kit = null)
    {
        kit ??= _kit;
        return new(kit.Guard, kit.InvoiceReader, kit.Representatives, kit.Commissions, kit.ReceivablesSettings, kit.Tenants.Object, kit.UnitOfWork.Object);
    }
}
