// <copyright file="ListHiveInspectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListHiveInspectionsQuery"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListHiveInspectionsQueryHandler(
    IRepository<Hive> hives,
    IRepository<HiveInspection> inspections,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListHiveInspectionsQuery, IReadOnlyList<HiveInspectionDto>>
{
    /// <summary>The most inspections returned.</summary>
    public const int MaxRows = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<HiveInspectionDto>> Handle(ListHiveInspectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<HiveInspectionDto>> HandleCoreAsync(ListHiveInspectionsQuery request, CancellationToken cancellationToken)
    {
        var hiveId = request.HiveId;
        if (!await hives.AnyAsync(h => h.Id == hiveId, cancellationToken).ConfigureAwait(false))
        {
            throw BeekeepingErrors.HiveNotFound();
        }

        var query = inspections.Query()
            .Where(i => i.HiveId == hiveId)
            .OrderByDescending(i => i.InspectedAt)
            .Take(MaxRows);
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<HiveInspectionDto>)];
    }
}
