// <copyright file="CreditManagementHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The credit management services (the limit service, the risk assessor and the customer lookup) on top of the receivables
/// harness, with helpers that seed customers, limits, open items and the role of the current user.
/// </summary>
public sealed class CreditManagementHarness
{
    public CreditManagementHarness()
    {
        Sales = new SalesOrderHarness();
        Receivables = Sales.Receivables;
        Customers = new CreditCustomerLookup(Sales.Contacts);
        Service = new CreditLimitService(Receivables.Limits, Receivables.Overrides, Receivables.Catalog, Receivables.Evaluator, Sales.UnitOfWork.Object, Sales.Clock.Object);
        Assessor = new CreditRiskAssessor(Receivables.StatusReader, Receivables.Items);
    }

    public SalesOrderHarness Sales { get; }

    public ReceivablesHarness Receivables { get; }

    public CreditCustomerLookup Customers { get; }

    public CreditLimitService Service { get; }

    public CreditRiskAssessor Assessor { get; }

    public DateOnly Today { get; } = SalesFixtures.Today;

    public DateTime Now { get; } = SalesFixtures.Now;

    public Contact AddCustomer(string company = "Acme") => Sales.AddContact(company);

    /// <summary>
    /// Gives the current user a role in the tenant of the credit manager guard.
    /// </summary>
    /// <param name="role">The role key.</param>
    public void GiveRole(string role) =>
        Receivables.Memberships.Items.Add(new TenantMembership(Receivables.Tenant.Id, Receivables.UserId, role));

#pragma warning disable S107
    public CreditLimit AddLimit(Guid customerId, decimal granted = 1000m, DateOnly? from = null, DateOnly? to = null, decimal insured = 0m, decimal coverage = 0m, bool active = true, CreditReactionPolicy reaction = CreditReactionPolicy.Warning, int? maxOverdueDays = null)
    {
        var validFrom = from ?? Today.AddDays(-30);
        var limit = new CreditLimit(customerId, "EUR", granted, validFrom);
        limit.Apply(new CreditLimitTerms("EUR", granted, insured, InsurerName: null, PolicyNumber: null, coverage, maxOverdueDays, OverdueToleranceAmount: 0m, reaction, validFrom, to, active, Notes: null));
        Receivables.Limits.Items.Add(limit);
        return limit;
    }
#pragma warning restore S107

    public ReceivableOpenItem AddOpenItem(Guid customerId, decimal open, int daysPastDue, int sequence = 1)
    {
        var item = new ReceivableOpenItem(customerId, invoiceId: null, sequence);
        item.Describe(customerId, ReceivableOpenItem.DocumentInvoice, $"INV-{sequence.ToString(CultureInfo.InvariantCulture)}", "EUR", open, Today.AddDays(-daysPastDue - 30), Today.AddDays(-daysPastDue));
        item.ApplyBalance(open, ReceivableStatus.Open, valueDate: null);
        Receivables.Items.Items.Add(item);
        return item;
    }

    public ReceivableOpenItem AddPaidItem(Guid customerId, int dueDaysAgo, int paidDaysAgo, int sequence = 1)
    {
        var item = new ReceivableOpenItem(customerId, invoiceId: null, sequence);
        item.Describe(customerId, ReceivableOpenItem.DocumentInvoice, $"PAID-{sequence.ToString(CultureInfo.InvariantCulture)}", "EUR", 100m, Today.AddDays(-dueDaysAgo - 30), Today.AddDays(-dueDaysAgo));
        item.ApplyBalance(0m, ReceivableStatus.Paid, Today.AddDays(-paidDaysAgo));
        Receivables.Items.Items.Add(item);
        return item;
    }

    public CreditLimitTerms Terms(decimal granted = 1000m, DateOnly? from = null, DateOnly? to = null, decimal insured = 0m, string? policy = null, string? insurer = null) =>
        new("EUR", granted, insured, insurer, policy, CoveragePercentage: 0m, MaxOverdueDays: null, OverdueToleranceAmount: 0m, CreditReactionPolicy.Warning, from ?? Today, to, IsActive: true, Notes: null);
}
