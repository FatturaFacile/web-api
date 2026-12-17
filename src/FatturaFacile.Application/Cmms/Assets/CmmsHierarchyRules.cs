// <copyright file="CmmsHierarchyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>A child is always on a deeper level than its parent.</summary>
/// <param name="book">The asset book.</param>
/// <param name="assets">The managed assets.</param>
public sealed class CmmsHierarchyRules(CmmsAssetBook book, IRepository<ManagedAsset> assets)
{
    /// <summary>Checks that a level may hang below a parent.</summary>
    /// <param name="level">The level of the child.</param>
    /// <param name="parentId">The parent.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The parent does not exist or is not on a higher level.</exception>
    public async Task EnsureBelowAsync(string level, Guid parentId, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(x => x.Id == parentId, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.ParentInvalid();
        }

        var (profile, _) = await book.ProfileAsync(parentId, cancellationToken).ConfigureAwait(false);
        if (CmmsVocabulary.Rank(level) <= CmmsVocabulary.Rank(CmmsVocabulary.ToLevel(profile.NodeType)))
        {
            throw CmmsErrors.LevelInvalid();
        }
    }
}
