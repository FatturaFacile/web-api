// <copyright file="ListMandatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Handles <see cref="ListMandatesQuery"/>.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="store">The mandate reader.</param>
public sealed class ListMandatesQueryHandler(IRepository<DirectDebitMandate> mandates, IGridQuery gridQuery, MandateStore store)
    : IRequestHandler<ListMandatesQuery, GridResult<MandateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MandateDto>> Handle(ListMandatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DirectDebitMandate> Filter(IQueryable<DirectDebitMandate> query, ListMandatesQuery request)
    {
        if (request.SchemeType is { Length: > 0 } scheme)
        {
            query = query.Where(m => m.SchemeType == scheme);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(m => m.Status == status);
        }

        if (request.SequenceType is { Length: > 0 } sequence)
        {
            query = query.Where(m => m.SequenceType == sequence);
        }

        if (request.CustomerId is { Length: > 0 })
        {
            // A filter value that is not an identifier matches nothing.
            var customer = Guid.TryParse(request.CustomerId, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(m => m.CustomerId == customer);
        }

        return string.IsNullOrWhiteSpace(request.Search) ? query : Search(query, request.Search.Trim().ToLowerInvariant());
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<DirectDebitMandate> Search(IQueryable<DirectDebitMandate> query, string term) =>
        query.Where(m => m.UniqueMandateReference.ToLower().Contains(term)
            || m.DebtorName.ToLower().Contains(term)
            || m.DebtorIban.ToLower().Contains(term));

    private async Task<GridResult<MandateDto>> HandleCoreAsync(ListMandatesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(mandates.Query(), request).OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id);
        var result = await gridQuery.ExecuteAsync(source, MandateGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<MandateDto>(values);
        }

        var page = result.Page!;
        var items = await store.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<MandateDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
