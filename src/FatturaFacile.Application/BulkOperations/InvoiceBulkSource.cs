// <copyright file="InvoiceBulkSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Invoices and documents, export and audit only, limited to the branches of the caller.</summary>
/// <param name="repository">The invoices.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="scope">The company and branch scope.</param>
public sealed class InvoiceBulkSource(IRepository<Invoice> repository, IQueryExecutor executor, ITenantProvider tenant, ICompanyBranchProvider scope)
    : BulkReadSource<Invoice>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["invoices"];

    /// <inheritdoc/>
    protected override IQueryable<Invoice> Restrict(IQueryable<Invoice> query)
    {
        if (scope.Branches.BranchIds is not { } branches)
        {
            return query;
        }

        var ids = branches.Cast<Guid?>().ToList();
        return query.Where(i => i.BranchId == null || ids.Contains(i.BranchId));
    }

    /// <inheritdoc/>
    protected override IReadOnlyDictionary<string, string?> Read(Invoice record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["invoice_number"] = record.InvoiceNumber,
            ["invoice_type"] = record.InvoiceType,
            ["date"] = BulkTextFormat.Date(record.Date),
            ["due_date"] = BulkTextFormat.Date(record.DueDate),
            ["currency"] = record.Currency,
            ["total_net"] = BulkTextFormat.Number(record.TotalNet),
            ["total_tax"] = BulkTextFormat.Number(record.TotalTax),
            ["total_gross"] = BulkTextFormat.Number(record.TotalGross),
            ["payment_status"] = record.PaymentStatus,
            ["status"] = record.Status,
            ["notes"] = record.Notes,
        };
    }
}
