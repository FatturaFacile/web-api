// <copyright file="ListHivesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="ListHivesQuery"/>.
/// </summary>
/// <param name="hives">The hives.</param>
/// <param name="factory">The hive view factory.</param>
public sealed class ListHivesQueryHandler(IRepository<Hive> hives, HiveDtoFactory factory)
    : IRequestHandler<ListHivesQuery, IReadOnlyList<HiveDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<HiveDto>> Handle(ListHivesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<HiveDto>> HandleCoreAsync(ListHivesQuery request, CancellationToken cancellationToken)
    {
        var status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status;
        Guid? apiaryId = null;
        if (!string.IsNullOrWhiteSpace(request.ApiaryId))
        {
            if (!Guid.TryParse(request.ApiaryId, out var parsed))
            {
                return [];
            }

            apiaryId = parsed;
        }

        var rows = await hives.ListAsync(
            h => (apiaryId == null || h.ApiaryId == apiaryId) && (status == null || h.Status == status),
            cancellationToken).ConfigureAwait(false);
        return await factory.CreateAsync([.. rows.OrderBy(h => h.Code, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
    }
}
