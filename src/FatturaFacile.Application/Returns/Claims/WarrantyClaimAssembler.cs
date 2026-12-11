// <copyright file="WarrantyClaimAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Builds the views of the warranty claims: the unit of the warranty and the number of the return authorisation.
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="rmas">The return authorisations.</param>
public sealed class WarrantyClaimAssembler(IRepository<Warranty> warranties, IRepository<Rma> rmas)
{
    /// <summary>
    /// Builds the views of some claims.
    /// </summary>
    /// <param name="claims">The claims.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the claims.</returns>
    public Task<IReadOnlyList<WarrantyClaimDto>> BuildAsync(IReadOnlyCollection<WarrantyClaim> claims, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(claims);
        return BuildCoreAsync(claims, cancellationToken);
    }

    private async Task<IReadOnlyList<WarrantyClaimDto>> BuildCoreAsync(IReadOnlyCollection<WarrantyClaim> claims, CancellationToken cancellationToken)
    {
        var warrantyIds = claims.Select(c => c.WarrantyId).Distinct().ToList();
        var rmaIds = claims.Where(c => c.RmaId is not null).Select(c => c.RmaId!.Value).Distinct().ToList();
        var warrantyRows = (await warranties.ListAsync(w => warrantyIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        var rmaRows = (await rmas.ListAsync(r => rmaIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        return
        [
            .. claims.Select(c =>
            {
                _ = warrantyRows.TryGetValue(c.WarrantyId, out var warranty);
                Rma? rma = null;
                _ = c.RmaId is { } rmaId && rmaRows.TryGetValue(rmaId, out rma);
                return new WarrantyClaimDto(
                    c.Id,
                    c.ClaimNumber,
                    c.WarrantyId,
                    warranty?.SerialNumber,
                    warranty?.LotNumber,
                    c.RmaId,
                    rma?.RmaNumber,
                    c.ClaimDate,
                    c.Description,
                    c.Status,
                    c.IsValid,
                    c.ValidityNote,
                    c.DecisionNotes,
                    c.DecidedAt,
                    c.ResolvedAt,
                    c.CreatedAt,
                    c.UpdatedAt);
            }),
        ];
    }
}
