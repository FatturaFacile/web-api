// <copyright file="MergePartnersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>
/// Merges two to six partners. Either "partner_ids" (the first is kept) or the survivor with the absorbed partners.
/// </summary>
/// <param name="PartnerIds">The partners.</param>
/// <param name="SurvivorPartnerId">The kept partner.</param>
/// <param name="AbsorbedPartnerIds">The partners to archive.</param>
/// <param name="FieldResolutions">Field to the partner whose value is kept.</param>
public sealed record MergePartnersCommand(
    IReadOnlyList<Guid>? PartnerIds = null,
    Guid? SurvivorPartnerId = null,
    IReadOnlyList<Guid>? AbsorbedPartnerIds = null,
    IReadOnlyDictionary<string, Guid>? FieldResolutions = null) : IRequest<IReadOnlyList<MergeAuditDto>>
{
    /// <summary>The partners of the request, the survivor first.</summary>
    /// <returns>The identifiers.</returns>
    public IReadOnlyList<Guid> AllPartnerIds()
    {
        if (AbsorbedPartnerIds is null)
        {
            var ids = PartnerIds ?? [];
            return SurvivorPartnerId is { } chosen && ids.Contains(chosen) ? [chosen, .. ids.Where(id => id != chosen)] : ids;
        }

        return SurvivorPartnerId is { } survivor ? [survivor, .. AbsorbedPartnerIds] : AbsorbedPartnerIds;
    }
}
