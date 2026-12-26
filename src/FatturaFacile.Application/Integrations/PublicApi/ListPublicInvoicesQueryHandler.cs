// <copyright file="ListPublicInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Handles <see cref="ListPublicInvoicesQuery"/> inside the tenant of the key.</summary>
/// <param name="invoices">The documents.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListPublicInvoicesQueryHandler(IRepository<Invoice> invoices, IQueryExecutor executor)
    : IRequestHandler<ListPublicInvoicesQuery, GridPagedResult<PublicInvoiceDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<PublicInvoiceDto>> Handle(ListPublicInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the 'StringComparison' method overloads", Justification = "Translated to SQL, portable across SQLite and PostgreSQL.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL LOWER() by EF Core.")]
    private async Task<GridPagedResult<PublicInvoiceDto>> HandleCoreAsync(ListPublicInvoicesQuery request, CancellationToken cancellationToken)
    {
        var source = invoices.Query();
        if (request.Status is { } status)
        {
            source = source.Where(i => i.Status == status);
        }

        if (request.InvoiceType is { } type)
        {
            source = source.Where(i => i.InvoiceType == type);
        }

        if (request.PaymentStatus is { } payment)
        {
            source = source.Where(i => i.PaymentStatus == payment);
        }

        if (request.ClientId is { } client)
        {
            source = source.Where(i => i.ContactId == client);
        }

        if (!string.IsNullOrWhiteSpace(request.Number))
        {
            var needle = request.Number.Trim().ToLowerInvariant();
            source = source.Where(i => i.InvoiceNumber.ToLower().Contains(needle));
        }

        if (request.DateFrom is { } from)
        {
            source = source.Where(i => i.Date >= from);
        }

        if (request.DateTo is { } to)
        {
            source = source.Where(i => i.Date <= to);
        }

        var page = request.Page ?? 1;
        var size = request.PerPage ?? GridRequest.DefaultPerPage;
        var total = await executor.CountAsync(source, cancellationToken).ConfigureAwait(false);
        var skip = (int)Math.Min((long)(page - 1) * size, int.MaxValue);
        var rows = await executor.ToListAsync(
            source.OrderByDescending(i => i.Date).ThenByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id).Skip(skip).Take(size),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<PublicInvoiceDto>([.. rows.Select(PublicInvoiceDto.From)], total, page, size);
    }
}
