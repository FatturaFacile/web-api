// <copyright file="ListFiscalRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.FiscalRates;

/// <summary>Handles <see cref="ListFiscalRatesQuery"/> (Laravel "AssetCatalogController::fiscalRates").</summary>
/// <param name="rates">The rates.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFiscalRatesQueryHandler(IRepository<FiscalDepreciationRate> rates, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListFiscalRatesQuery, IReadOnlyList<FiscalRateDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<FiscalRateDto>> Handle(ListFiscalRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<FiscalDepreciationRate> Search(IQueryable<FiscalDepreciationRate> query, string term) =>
        query.Where(r => r.CategoryCode.ToLower().Contains(term) || r.CategoryName.ToLower().Contains(term) || r.SectorName.ToLower().Contains(term));

    private async Task<IReadOnlyList<FiscalRateDto>> HandleCoreAsync(ListFiscalRatesQuery request, CancellationToken cancellationToken)
    {
        var query = rates.Query().Where(r => r.IsActive);
        if (!string.IsNullOrEmpty(request.Jurisdiction))
        {
            var jurisdiction = request.Jurisdiction.ToUpperInvariant();
            query = query.Where(r => r.Jurisdiction == jurisdiction);
        }

        if (!string.IsNullOrEmpty(request.SectorCode))
        {
            var sector = request.SectorCode;
            query = query.Where(r => r.SectorCode == sector);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = Search(query, request.Search.Trim().ToLowerInvariant());
        }

        var ordered = query.OrderBy(r => r.Jurisdiction).ThenBy(r => r.SectorCode).ThenBy(r => r.CategoryCode).Take(Limit);
        var found = await executor.ToListAsync(ordered, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(r => mapper.Map<FiscalRateDto>(r) with { LocalizedCategoryName = FiscalRateNames.Localized(r, request.Locale) })];
    }
}
