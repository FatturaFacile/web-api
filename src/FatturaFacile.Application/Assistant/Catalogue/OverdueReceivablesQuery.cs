// <copyright file="OverdueReceivablesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: overdue customer invoices, oldest first.
/// </summary>
/// <param name="invoices">The sales invoice repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The date/time provider.</param>
public sealed class OverdueReceivablesQuery(
    IRepository<Invoice> invoices,
    IQueryExecutor executor,
    IDateTimeProvider clock) : ICatalogueQuery
{
    private static readonly IReadOnlyDictionary<string, CatalogueParameterRule> DefaultParameters =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal)
        {
            ["limit"] = new(1, 50, 10),
        };

    /// <inheritdoc/>
    public string Key => "overdue_receivables";

    /// <inheritdoc/>
    public string Module => "invoicing";

    /// <inheritdoc/>
    public string Description => "Customer invoices past their due date, oldest first";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "fatture scadute",
        "fatture in ritardo",
        "clienti in ritardo",
        "overdue invoices",
        "overdue",
        "überfällige rechnungen",
        "factures en retard",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => DefaultParameters;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var limit = parameters.GetValueOrDefault("limit", 10);

        var query = invoices.Query()
            .Where(i => i.TenantId == tenantId && i.PaymentStatus != InvoiceStatuses.Paid)
            .Where(i => i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote)
            .Where(i => i.DueDate != null && i.DueDate < today)
            .OrderBy(i => i.DueDate)
            .Take(limit)
            .Select(i => new { i.InvoiceNumber, i.DueDate, i.Currency, i.TotalGross, i.TotalPaid });

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows.Select(r => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["invoice_number"] = r.InvoiceNumber,
                ["due_date"] = r.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["currency"] = r.Currency,
                ["open_amount"] = r.TotalGross - r.TotalPaid,
            }),
        ];
    }
}
