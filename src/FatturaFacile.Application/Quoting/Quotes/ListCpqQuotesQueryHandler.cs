// <copyright file="ListCpqQuotesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// Handles <see cref="ListCpqQuotesQuery"/> (Laravel "ListQuotesHandler").
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListCpqQuotesQueryHandler(IRepository<CpqQuote> quotes, IQueryExecutor executor) : IRequestHandler<ListCpqQuotesQuery, CpqQuotePageDto>
{
    /// <summary>The largest page.</summary>
    public const int MaxPerPage = 100;

    /// <inheritdoc/>
    public Task<CpqQuotePageDto> Handle(ListCpqQuotesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<CpqQuote> Filter(IQueryable<CpqQuote> source, ListCpqQuotesQuery request)
    {
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            source = source.Where(q => q.Status == status);
        }

        if (!string.IsNullOrEmpty(request.ContactId))
        {
            var contact = ParseGuid(request.ContactId);
            source = source.Where(q => q.ContactId == contact);
        }

        if (!string.IsNullOrEmpty(request.SalesRepId))
        {
            var rep = ParseGuid(request.SalesRepId);
            source = source.Where(q => q.SalesRepId == rep);
        }

        if (!string.IsNullOrEmpty(request.RootQuoteId))
        {
            var root = ParseGuid(request.RootQuoteId);
            source = source.Where(q => q.RootQuoteId == root);
        }

        if (!string.IsNullOrEmpty(request.ExpiringBefore))
        {
            source = DateOnly.TryParseExact(request.ExpiringBefore, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
                ? source.Where(q => q.ValidUntil != null && q.ValidUntil <= day)
                : source.Where(_ => false);
        }

        return source;
    }

    private static Guid ParseGuid(string value) => Guid.TryParse(value, out var id) ? id : Guid.Empty;

    private async Task<CpqQuotePageDto> HandleCoreAsync(ListCpqQuotesQuery request, CancellationToken cancellationToken)
    {
        var perPage = Math.Clamp(request.PerPage, 1, MaxPerPage);
        var page = Math.Max(1, request.Page);
        var filtered = Filter(quotes.Query(), request);
        var total = await executor.CountAsync(filtered, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(filtered.OrderByDescending(q => q.CreatedAt).ThenByDescending(q => q.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        return new CpqQuotePageDto([.. rows.Select(CpqQuotePresenter.Present)], total, perPage, page);
    }
}
