// <copyright file="SavedQueryPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BusinessIntelligence;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Adds to saved queries what depends on the caller.</summary>
/// <param name="access">The access rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavedQueryPresenter(BiAccess access, IMapper mapper)
{
    /// <summary>Presents saved queries.</summary>
    /// <param name="queries">The queries.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The presented queries, in the same order.</returns>
    public Task<IReadOnlyList<SavedQueryDto>> PresentAsync(IReadOnlyList<BiSavedQuery> queries, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(queries);
        return PresentCoreAsync(queries, cancellationToken);
    }

    /// <summary>Presents one saved query.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The presented query.</returns>
    public async Task<SavedQueryDto> PresentAsync(BiSavedQuery query, CancellationToken cancellationToken) =>
        (await PresentAsync([query], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<SavedQueryDto>> PresentCoreAsync(IReadOnlyList<BiSavedQuery> queries, CancellationToken cancellationToken)
    {
        var ids = queries.Select(q => q.Id).ToArray();
        var permissions = await access.PermissionsAsync(BiVocabulary.SavedQueryResource, ids, cancellationToken).ConfigureAwait(false);
        var names = await access.NamesAsync(queries.Select(q => q.OwnerId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. queries.Select(q =>
            {
                var level = access.Level(q, permissions);
                return mapper.Map<SavedQueryDto>(q) with
                {
                    OwnerName = names.GetValueOrDefault(q.OwnerId),
                    IsOwner = q.OwnerId == access.UserId,
                    CanEdit = string.Equals(level, BiVocabulary.Owner, StringComparison.Ordinal) || string.Equals(level, BiVocabulary.Edit, StringComparison.Ordinal),
                };
            }),
        ];
    }
}
