// <copyright file="OverdueInvoicesWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// Customer invoices past their due date with an open balance (credit notes and proformas are not receivables).
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The payments of the invoices.</param>
/// <param name="contacts">The customers.</param>
/// <param name="context">The clock and the currency.</param>
public sealed class OverdueInvoicesWidget(
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IRepository<Contact> contacts,
    DashboardContext context) : DashboardWidgetBase
{
    /// <summary>The identifier of the widget.</summary>
    public const string WidgetId = "overdue_invoices";

    /// <inheritdoc/>
    public override string Id => WidgetId;

    /// <inheritdoc/>
    public override string Title => "Overdue invoices";

    /// <inheritdoc/>
    public override string Description => "Customer invoices past their due date, with the average delay.";

    /// <inheritdoc/>
    public override string Type => "data_table";

    /// <inheritdoc/>
    public override int DefaultWidth => 12;

    /// <inheritdoc/>
    public override int DefaultHeight => 4;

    /// <inheritdoc/>
    public override IReadOnlyList<WidgetOption> Options { get; } = [WidgetOption.Number("limit", 1, 50, 10)];

    /// <inheritdoc/>
    public override Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken) =>
        GetCoreAsync((int)Resolve(settings)["limit"], cancellationToken);

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string? NameOf(Contact? contact) => contact is null ? null : DisplayName(contact);

    private static string DisplayName(Contact contact) =>
        string.IsNullOrWhiteSpace(contact.CompanyName) ? $"{contact.FirstName} {contact.LastName}".Trim() : contact.CompanyName;

    private async Task<object> GetCoreAsync(int limit, CancellationToken cancellationToken)
    {
        var today = context.Today;
        var late = await invoices.ListAsync(
            i => i.InvoiceType != InvoiceTypes.CreditNote
                && i.InvoiceType != InvoiceTypes.Proforma
                && i.PaymentStatus != InvoiceStatuses.Paid
                && i.DueDate < today,
            cancellationToken).ConfigureAwait(false);
        var invoiceIds = late.Select(i => i.Id).ToList();
        var paid = (await payments.ListAsync(p => invoiceIds.Contains(p.InvoiceId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => p.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));
        var contactIds = late.Select(i => i.ContactId).Distinct().ToList();
        var customers = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var rows = late
            .Select(i => new
            {
                Invoice = i,
                Overdue = today.DayNumber - i.DueDate!.Value.DayNumber,
                Outstanding = Round(i.TotalGross - paid.GetValueOrDefault(i.Id)),
            })
            .Where(r => r.Outstanding > 0)
            .OrderByDescending(r => r.Overdue)
            .ThenBy(r => r.Invoice.InvoiceNumber, StringComparer.Ordinal)
            .ToList();
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["currency"] = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false),
            ["count"] = rows.Count,
            ["total_outstanding"] = Round(rows.Sum(r => r.Outstanding)),
            ["average_days_overdue"] = rows.Count == 0 ? 0m : Math.Round((decimal)rows.Average(r => r.Overdue), 1, MidpointRounding.AwayFromZero),
            ["invoices"] = rows.Take(limit).Select(r => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = r.Invoice.Id,
                ["invoice_number"] = r.Invoice.InvoiceNumber,
                ["contact_name"] = NameOf(customers.GetValueOrDefault(r.Invoice.ContactId)),
                ["due_date"] = r.Invoice.DueDate!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["days_overdue"] = r.Overdue,
                ["outstanding"] = r.Outstanding,
            }).ToList(),
        };
    }
}
