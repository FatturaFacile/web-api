// <copyright file="InternalTransferViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Builds the views of the transfers with the codes and names of their centers.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class InternalTransferViews(IRepository<ResponsibilityCenter> centers, IMapper mapper)
{
    /// <summary>Builds the views.</summary>
    /// <param name="transfers">The transfers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views in the same order.</returns>
    public Task<IReadOnlyList<InternalTransferDto>> ViewAsync(IReadOnlyList<InternalTransfer> transfers, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transfers);
        return ViewCoreAsync(transfers, cancellationToken);
    }

    private async Task<IReadOnlyList<InternalTransferDto>> ViewCoreAsync(IReadOnlyList<InternalTransfer> transfers, CancellationToken cancellationToken)
    {
        List<Guid> ids = [.. transfers.SelectMany(t => new[] { t.FromCenterId, t.ToCenterId }).Distinct()];
        var byId = (await centers.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return
        [
            .. transfers.Select(t => mapper.Map<InternalTransferDto>(t) with
            {
                FromCenterCode = byId.GetValueOrDefault(t.FromCenterId)?.Code,
                FromCenterName = byId.GetValueOrDefault(t.FromCenterId)?.Name,
                ToCenterCode = byId.GetValueOrDefault(t.ToCenterId)?.Code,
                ToCenterName = byId.GetValueOrDefault(t.ToCenterId)?.Name,
            }),
        ];
    }
}
