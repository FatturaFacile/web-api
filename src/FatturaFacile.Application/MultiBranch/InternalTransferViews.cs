// <copyright file="InternalTransferViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Fills the activity codes of the internal transfer views.</summary>
/// <param name="activities">The separate activities.</param>
public sealed class InternalTransferViews(IRepository<SeparateVatActivityArt36> activities)
{
    /// <summary>Fills the codes of the activities.</summary>
    /// <param name="views">The views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed views.</returns>
    public Task<IReadOnlyList<InternalTransferDto>> CompleteAsync(IReadOnlyList<InternalTransferDto> views, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(views);
        return CompleteCoreAsync(views, cancellationToken);
    }

    private async Task<IReadOnlyList<InternalTransferDto>> CompleteCoreAsync(IReadOnlyList<InternalTransferDto> views, CancellationToken cancellationToken)
    {
        var ids = views.SelectMany(v => new[] { v.FromActivityId, v.ToActivityId }).Distinct().ToList();
        var codes = (await activities.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.ActivityCode);
        return [.. views.Select(v => v with { FromActivityCode = codes.GetValueOrDefault(v.FromActivityId), ToActivityCode = codes.GetValueOrDefault(v.ToActivityId) })];
    }
}
