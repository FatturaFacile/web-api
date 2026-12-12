// <copyright file="ListEffectsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Handles <see cref="ListEffectsQuery"/> (Laravel "EffectRegistry::paginate").</summary>
/// <param name="effects">The effects.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="reader">The effect reader.</param>
public sealed class ListEffectsQueryHandler(IRepository<PortfolioEffect> effects, IGridQuery gridQuery, EffectReader reader)
    : IRequestHandler<ListEffectsQuery, GridResult<EffectDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EffectDto>> Handle(ListEffectsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static Guid? Key(string? value) => Guid.TryParse(value, out var id) ? id : null;

    private static IQueryable<PortfolioEffect> Filter(IQueryable<PortfolioEffect> query, EffectFilters filters)
    {
        var statuses = (filters.Status ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        if (statuses.Count > 0)
        {
            query = query.Where(e => statuses.Contains(e.Status));
        }

        if (filters.EffectType is { Length: > 0 } type)
        {
            query = query.Where(e => e.EffectType == type);
        }

        if (filters.Direction is { Length: > 0 } direction)
        {
            query = query.Where(e => e.Direction == direction);
        }

        if (filters.StampStatus is { Length: > 0 } stamp)
        {
            query = query.Where(e => e.StampDutyStatus == stamp);
        }

        // A filter value that is not an identifier matches nothing.
        if (filters.CustomerId is { Length: > 0 })
        {
            var customer = Key(filters.CustomerId) ?? Guid.Empty;
            query = query.Where(e => e.CustomerId == customer);
        }

        if (filters.SupplierId is { Length: > 0 })
        {
            var supplier = Key(filters.SupplierId) ?? Guid.Empty;
            query = query.Where(e => e.SupplierId == supplier);
        }

        if (filters.BankAccountId is { Length: > 0 })
        {
            var account = Key(filters.BankAccountId) ?? Guid.Empty;
            query = query.Where(e => e.BankAccountId == account);
        }

        if (Day(filters.DueFrom) is { } from)
        {
            query = query.Where(e => e.DueDate >= from);
        }

        if (Day(filters.DueTo) is { } to)
        {
            query = query.Where(e => e.DueDate <= to);
        }

        return string.IsNullOrWhiteSpace(filters.Search) ? query : Search(query, filters.Search.Trim().ToLowerInvariant());
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<PortfolioEffect> Search(IQueryable<PortfolioEffect> query, string term) =>
        query.Where(e => e.EffectNumber.ToLower().Contains(term)
            || e.ProtocolNumber.ToLower().Contains(term)
            || (e.DraweeName != null && e.DraweeName.ToLower().Contains(term)));

    private async Task<GridResult<EffectDto>> HandleCoreAsync(ListEffectsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(effects.Query(), request.Filters).OrderBy(e => e.DueDate).ThenBy(e => e.ProtocolNumber);
        var result = await gridQuery.ExecuteAsync(source, EffectGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<EffectDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<EffectDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
