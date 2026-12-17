// <copyright file="CadImportReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Builds the responses of import sessions.</summary>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CadImportReader(IRepository<ManufacturingItem> items, IMapper mapper)
{
    /// <summary>Describes sessions.</summary>
    /// <param name="sessions">The sessions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The responses in the same order.</returns>
    public Task<IReadOnlyList<CadImportDto>> DescribeAsync(IReadOnlyCollection<CadImportSession> sessions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessions);
        return DescribeCoreAsync(sessions, cancellationToken);
    }

    /// <summary>Describes one session.</summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public async Task<CadImportDto> DescribeAsync(CadImportSession session, CancellationToken cancellationToken) =>
        (await DescribeAsync([session], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<CadImportDto>> DescribeCoreAsync(IReadOnlyCollection<CadImportSession> sessions, CancellationToken cancellationToken)
    {
        var ids = sessions.Where(s => s.ProductId is not null).Select(s => s.ProductId!.Value).Distinct().ToList();
        var found = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return
        [
            .. sessions.Select(s => mapper.Map<CadImportDto>(s) with
            {
                Product = s.ProductId is { } id && found.TryGetValue(id, out var item)
                    ? new RevisionItemDto { Id = item.Id, ItemCode = item.ItemCode, Name = item.Name }
                    : null,
            }),
        ];
    }
}
