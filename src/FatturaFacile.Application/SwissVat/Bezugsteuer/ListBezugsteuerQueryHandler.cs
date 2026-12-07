// <copyright file="ListBezugsteuerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Handles <see cref="ListBezugsteuerQuery"/>: the newest invoices first.
/// </summary>
/// <param name="entries">The reverse-charge entry repository.</param>
public sealed class ListBezugsteuerQueryHandler(IRepository<SwissVatBezugsteuerEntry> entries)
    : IRequestHandler<ListBezugsteuerQuery, IReadOnlyList<SwissVatBezugsteuerDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SwissVatBezugsteuerDto>> Handle(ListBezugsteuerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SwissVatBezugsteuerDto>> HandleCoreAsync(ListBezugsteuerQuery query, CancellationToken cancellationToken)
    {
        var rows = await entries.ListAsync(
            e => query.Status == null || e.Status == query.Status,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .Where(e => (query.PeriodFrom is null || e.InvoiceDate >= query.PeriodFrom)
                    && (query.PeriodTo is null || e.InvoiceDate <= query.PeriodTo))
                .OrderByDescending(static e => e.InvoiceDate)
                .ThenByDescending(static e => e.CreatedAt)
                .Select(SwissVatBezugsteuerDto.From),
        ];
    }
}
