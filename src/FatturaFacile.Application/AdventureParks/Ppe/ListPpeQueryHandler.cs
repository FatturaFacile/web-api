// <copyright file="ListPpeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Handles <see cref="ListPpeQuery"/>.
/// </summary>
/// <param name="assets">The items.</param>
/// <param name="executor">Runs the query.</param>
/// <param name="clock">The clock.</param>
public sealed class ListPpeQueryHandler(IRepository<PpeAsset> assets, IQueryExecutor executor, IDateTimeProvider clock)
    : IRequestHandler<ListPpeQuery, IReadOnlyList<PpeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PpeDto>> Handle(ListPpeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(PpeAsset asset, string term) =>
        new[] { asset.SerialCode, asset.Brand, asset.Model, asset.BatchNumber }
            .Any(value => value?.Contains(term, StringComparison.OrdinalIgnoreCase) == true);

    private async Task<IReadOnlyList<PpeDto>> HandleCoreAsync(ListPpeQuery request, CancellationToken cancellationToken)
    {
        // An empty filter does not restrict the list; the register is returned whole, so the text search runs in memory.
        var category = string.IsNullOrEmpty(request.Category) ? null : request.Category;
        var size = string.IsNullOrEmpty(request.Size) ? null : request.Size;
        var status = string.IsNullOrEmpty(request.Status) ? null : request.Status;
        var query = assets.Query()
            .Where(a => category == null || a.Category == category)
            .Where(a => size == null || a.Size == size)
            .Where(a => status == null || a.Status == status);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        var term = request.Search?.Trim() ?? string.Empty;
        var today = DateOnly.FromDateTime(clock.UtcNow);
        return
        [
            .. rows.Where(a => term.Length == 0 || Matches(a, term))
                .OrderBy(a => a.SerialCode, StringComparer.Ordinal)
                .Select(a => PpeDto.From(a, today)),
        ];
    }
}
