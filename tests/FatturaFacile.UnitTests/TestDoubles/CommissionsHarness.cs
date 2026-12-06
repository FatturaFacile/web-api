// <copyright file="CommissionsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The in-memory repositories, collaborators and services of the commission handlers, for a caller with a given role.
/// </summary>
public sealed class CommissionsHarness
{
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    public CommissionsHarness(string role = TenantRoles.Owner)
    {
        Tenants.SetupGet(t => t.TenantId).Returns(TenantId);
        User.SetupGet(u => u.UserId).Returns(UserId);
        Clock.SetupGet(c => c.UtcNow).Returns(Now);
        Accounts.Setup(a => a.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Poster.Setup(p => p.PostAsync(It.IsAny<CommissionJournalRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(CommissionPostingResult.Booked(null));
        Memberships.Items.Add(new TenantMembership(TenantId, UserId, role));
        Guard = new CommissionAccessGuard(Memberships, Representatives, User.Object, Tenants.Object);
        InvoiceReader = new CommissionInvoices(Invoices, Orders, Representatives);
        StatementPoster = new CommissionStatementPoster(Settings, Accounts.Object, Poster.Object);
        ReceivablesSettings = new ReceivablesSettings(Accounting, Tenants.Object);
    }

    public DateTime Now { get; } = new(2026, 2, 10, 8, 0, 0, DateTimeKind.Utc);

    public Guid TenantId { get; } = Guid.NewGuid();

    public Guid UserId { get; } = Guid.NewGuid();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<ICurrentUserService> User { get; } = new();

    public Mock<IDateTimeProvider> Clock { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public Mock<IChartAccountLookup> Accounts { get; } = new();

    public Mock<ICommissionJournalPoster> Poster { get; } = new();

    public InMemoryRepository<TenantMembership> Memberships { get; } = new();

    public InMemoryRepository<SalesRepresentative> Representatives { get; } = new();

    public InMemoryRepository<SalesTeam> Teams { get; } = new();

    public InMemoryRepository<SalesTarget> Targets { get; } = new();

    public InMemoryRepository<SalesCommission> Commissions { get; } = new();

    public InMemoryRepository<SalesCommissionStatement> Statements { get; } = new();

    public InMemoryRepository<SalesCommissionSetting> Settings { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public InMemoryRepository<SalesOrder> Orders { get; } = new();

    public InMemoryRepository<Tenant> Accounting { get; } = new();

    public CommissionAccessGuard Guard { get; }

    public CommissionInvoices InvoiceReader { get; }

    public CommissionStatementPoster StatementPoster { get; }

    public ReceivablesSettings ReceivablesSettings { get; }

    public static void SetStatus(Invoice invoice, string status) => SetField(invoice, nameof(Invoice.Status), status);

    public SalesRepresentative AddRepresentative(decimal rate = 10m, Guid? user = null, Guid? team = null, string name = "Rita")
    {
        var representative = new SalesRepresentative(string.Create(CultureInfo.InvariantCulture, $"R-{Representatives.Items.Count}"), name, rate);
        representative.AssignTenant(TenantId);
        representative.LinkUser(user);
        representative.AssignToTeam(team);
        Representatives.Items.Add(representative);
        return representative;
    }

    public SalesTeam AddTeam(string name = "North")
    {
        var team = new SalesTeam(name);
        team.AssignTenant(TenantId);
        Teams.Items.Add(team);
        return team;
    }

    public SalesTarget AddTarget(Guid? representative, Guid? team, DateOnly start, DateOnly end, decimal amount = 1000m, string currency = "EUR")
    {
        var target = new SalesTarget(representative, team, start, end, amount, currency);
        target.AssignTenant(TenantId);
        Targets.Items.Add(target);
        return target;
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder mirrors the fields of the invoice.")]
    public Invoice AddInvoice(DateOnly date, decimal net, Guid? agent = null, string type = InvoiceTypes.Standard, string currency = "EUR", Guid? order = null, Guid? original = null, string number = "INV-1", bool issue = true)
    {
        var invoice = new Invoice(Guid.NewGuid(), number, type, date, currency);
        invoice.AssignTenant(TenantId);
        invoice.SetTotals(net, 0m, net, 0m, net);
        invoice.SetSources(null, order, null, null, original);
        if (issue)
        {
            invoice.Approve();
            invoice.Issue(Now, null);
        }

        SetField(invoice, nameof(Invoice.SalesRepId), agent);
        Invoices.Items.Add(invoice);
        return invoice;
    }

    public SalesOrder AddOrder(Guid? agent)
    {
        var order = new SalesOrder(Guid.NewGuid(), string.Create(CultureInfo.InvariantCulture, $"SO-{Orders.Items.Count}"), new DateOnly(2026, 1, 5), "EUR");
        order.AssignTenant(TenantId);
        SetField(order, nameof(SalesOrder.SalesRepId), agent);
        Orders.Items.Add(order);
        return order;
    }

    public SalesCommissionStatement AddStatement(Guid representative, Action<SalesCommissionStatement>? configure = null)
    {
        var statement = new SalesCommissionStatement(representative, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "EUR", 1000m, 100m);
        statement.AssignTenant(TenantId);
        configure?.Invoke(statement);
        Statements.Items.Add(statement);
        return statement;
    }

    public SalesCommission AddCommission(Guid representative, Invoice invoice, decimal baseAmount = 1000m, decimal rate = 10m, Guid? statement = null)
    {
        var commission = new SalesCommission(representative, invoice.Id, baseAmount, rate);
        commission.AssignTenant(TenantId);
        if (statement is { } statementId)
        {
            commission.JoinStatement(statementId);
        }

        Commissions.Items.Add(commission);
        return commission;
    }

    public SalesCommissionSetting AddSettings(Guid expense, Guid payable)
    {
        var setting = new SalesCommissionSetting();
        setting.AssignTenant(TenantId);
        setting.SetAccounts(expense, payable);
        Settings.Items.Add(setting);
        return setting;
    }

    private static void SetField(object target, string property, object? value)
    {
        var field = target.GetType().GetField($"<{property}>k__BackingField", Fields)!;
        field.SetValue(target, value);
    }
}
