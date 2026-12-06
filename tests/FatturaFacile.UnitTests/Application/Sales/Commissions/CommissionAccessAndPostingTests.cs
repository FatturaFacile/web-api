// <copyright file="CommissionAccessAndPostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Sales.Commissions;

public sealed class CommissionAccessAndPostingTests
{
    [Theory]
    [InlineData("owner", true)]
    [InlineData("admin", true)]
    [InlineData("accountant", true)]
    [InlineData("sales_manager", true)]
    [InlineData("accountant_readonly", false)]
    [InlineData("member", false)]
    public async Task Guard_AllowsTheManagerRolesOnly(string role, bool manager)
    {
        var kit = new CommissionsHarness(role);

        Assert.Equal(manager, await kit.Guard.IsManagerAsync(CancellationToken.None));
        if (manager)
        {
            await kit.Guard.EnsureManagerAsync(CancellationToken.None);
        }
        else
        {
            _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => kit.Guard.EnsureManagerAsync(CancellationToken.None));
        }
    }

    [Fact]
    public async Task Guard_RefusesAnAnonymousCallerAndAMissingTenant()
    {
        var kit = new CommissionsHarness();
        var anonymous = new Mock<ICurrentUserService>();
        var noTenant = new Mock<ITenantProvider>();

        var withoutUser = new CommissionAccessGuard(kit.Memberships, kit.Representatives, anonymous.Object, kit.Tenants.Object);
        var withoutTenant = new CommissionAccessGuard(kit.Memberships, kit.Representatives, kit.User.Object, noTenant.Object);

        Assert.False(await withoutUser.IsManagerAsync(CancellationToken.None));
        Assert.False(await withoutTenant.IsManagerAsync(CancellationToken.None));
        Assert.Null(await withoutUser.FindOwnRepresentativeAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Guard_RefusesAMemberWithoutMembership()
    {
        var kit = new CommissionsHarness();
        kit.Memberships.Items.Clear();

        Assert.False(await kit.Guard.IsManagerAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Guard_FindsTheRepresentativeLinkedToTheCaller()
    {
        var kit = new CommissionsHarness("member");
        _ = kit.AddRepresentative();
        var own = kit.AddRepresentative(user: kit.UserId);

        Assert.Equal(own.Id, (await kit.Guard.FindOwnRepresentativeAsync(CancellationToken.None))!.Id);
    }

    [Fact]
    public async Task Poster_WithoutSettings_AsksTheLedgerWithoutAccounts()
    {
        var kit = new CommissionsHarness();
        var statement = kit.AddStatement(kit.AddRepresentative().Id, s => s.Approve(null, DateTime.UtcNow));

        var refusal = await kit.StatementPoster.TryPostAsync(statement, CancellationToken.None);

        Assert.Null(refusal);
        kit.Poster.Verify(p => p.PostAsync(It.Is<CommissionJournalRequest>(r => r.ExpenseAccountId == null && r.PayableAccountId == null), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal(SalesCommissionStatement.LedgerPosted, statement.LedgerStatus);
    }

    [Fact]
    public async Task Poster_RefusesAccountsThatDoNotBelongToTheCompany()
    {
        var kit = new CommissionsHarness();
        var expense = Guid.NewGuid();
        var payable = Guid.NewGuid();
        _ = kit.AddSettings(expense, payable);
        kit.Accounts.Setup(a => a.ExistsAsync(payable, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var statement = kit.AddStatement(kit.AddRepresentative().Id, s => s.Approve(null, DateTime.UtcNow));

        var refusal = await kit.StatementPoster.TryPostAsync(statement, CancellationToken.None);

        Assert.Equal(CommissionStatementPoster.ForeignAccountsReason, refusal);
        Assert.Equal((CommissionStatementPoster.ForeignAccountsReason, SalesCommissionStatement.LedgerPending), (statement.LedgerError, statement.LedgerStatus));
        kit.Poster.Verify(p => p.PostAsync(It.IsAny<CommissionJournalRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Poster_RefusesWhenTheExpenseAccountDoesNotExist()
    {
        var kit = new CommissionsHarness();
        var expense = Guid.NewGuid();
        _ = kit.AddSettings(expense, Guid.NewGuid());
        kit.Accounts.Setup(a => a.ExistsAsync(expense, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var statement = kit.AddStatement(kit.AddRepresentative().Id, s => s.Approve(null, DateTime.UtcNow));

        Assert.Equal(CommissionStatementPoster.ForeignAccountsReason, await kit.StatementPoster.TryPostAsync(statement, CancellationToken.None));
    }

    [Fact]
    public async Task Poster_RejectsANullStatement()
    {
        var kit = new CommissionsHarness();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => kit.StatementPoster.TryPostAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void PostingResult_DescribesTheAnswerOfTheLedger()
    {
        var entry = Guid.NewGuid();

        var booked = CommissionPostingResult.Booked(entry);
        var refused = CommissionPostingResult.Refuse("No");

        Assert.Equal((false, entry, null), (booked.IsRefused, booked.JournalEntryId, booked.RefusalReason));
        Assert.Equal((true, null, "No"), (refused.IsRefused, refused.JournalEntryId, refused.RefusalReason));
        Assert.Throws<ArgumentException>(() => CommissionPostingResult.Refuse(" "));
    }

    [Fact]
    public void Invoices_SignTheNetOfCreditNotes()
    {
        var kit = new CommissionsHarness();
        var day = new DateOnly(2026, 1, 1);

        var standard = CommissionInvoices.SignedNet(kit.AddInvoice(day, 100.005m));
        var credit = CommissionInvoices.SignedNet(kit.AddInvoice(day, 40m, type: InvoiceTypes.CreditNote));
        var negative = CommissionInvoices.SignedNet(kit.AddInvoice(day, -40m, type: InvoiceTypes.CreditNote));

        Assert.Equal((100.01m, -40m, -40m), (standard, credit, negative));
        Assert.Throws<ArgumentNullException>(() => CommissionInvoices.SignedNet(null!));
    }

    [Fact]
    public async Task Invoices_RejectNullArguments()
    {
        var kit = new CommissionsHarness();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => kit.InvoiceReader.AgentsOfAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => kit.InvoiceReader.NetSalesAsync(null!, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "EUR", CancellationToken.None));
    }

    [Fact]
    public void Registration_AddsTheCommissionServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddCommissions();

        Assert.Same(services, returned);
        foreach (var type in new[] { typeof(CommissionAccessGuard), typeof(CommissionInvoices), typeof(CommissionStatementPoster) })
        {
            Assert.Equal(ServiceLifetime.Scoped, Assert.Single(services, d => d.ServiceType == type).Lifetime);
        }

        Assert.Throws<ArgumentNullException>(() => CommissionsRegistration.AddCommissions(null!));
    }
}
