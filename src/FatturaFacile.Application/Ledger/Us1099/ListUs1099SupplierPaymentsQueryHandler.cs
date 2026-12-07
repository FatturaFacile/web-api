// <copyright file="ListUs1099SupplierPaymentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="ListUs1099SupplierPaymentsQuery"/>: needs accounting access (Laravel policy "viewRegisters"). The supplier
/// payments of type "payment" that no live 1099 payment is linked to are returned, the latest first, with the number of the
/// supplier invoice they pay; at most 500 are returned.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="supplierPayments">The supplier payment repository.</param>
/// <param name="payments">The 1099 payment repository.</param>
/// <param name="invoices">The supplier invoice repository.</param>
public sealed class ListUs1099SupplierPaymentsQueryHandler(
    LedgerAccountingAccess access,
    IRepository<SupplierPayment> supplierPayments,
    IRepository<Us1099Payment> payments,
    IRepository<PassiveInvoice> invoices)
    : IRequestHandler<ListUs1099SupplierPaymentsQuery, IReadOnlyList<Us1099SupplierPaymentDto>>
{
    /// <summary>
    /// The most supplier payments the list returns.
    /// </summary>
    public const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<Us1099SupplierPaymentDto>> Handle(ListUs1099SupplierPaymentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<Us1099SupplierPaymentDto>> HandleCoreAsync(ListUs1099SupplierPaymentsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var linked = (await payments.ListAsync(p => p.SupplierPaymentId != null, cancellationToken).ConfigureAwait(false))
            .Select(p => p.SupplierPaymentId)
            .ToHashSet();
        var (first, last) = request.Year is { } year ? Us1099Years.Bounds(year) : (DateOnly.MinValue, DateOnly.MaxValue);
        var rows = (await supplierPayments.ListAsync(p => p.Type == SupplierPayment.PaymentType && p.PaidAt >= first && p.PaidAt <= last, cancellationToken).ConfigureAwait(false))
            .Where(p => !linked.Contains(p.Id))
            .OrderByDescending(p => p.PaidAt)
            .ThenBy(p => p.Id)
            .Take(Limit)
            .ToList();
        var invoiceIds = rows.Select(p => p.PassiveInvoiceId).Distinct().ToList();
        var numbers = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(i => i.Id, i => i.InvoiceNumber);
        return [.. rows.Select(p => Us1099SupplierPaymentDto.From(p, numbers.GetValueOrDefault(p.PassiveInvoiceId)))];
    }
}
