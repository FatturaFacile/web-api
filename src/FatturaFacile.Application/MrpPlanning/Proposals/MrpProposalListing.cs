// <copyright file="MrpProposalListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>The grid columns of the proposals.</summary>
public static class MrpProposalListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<MrpActionProposal> Columns { get; } = new GridColumnMap<MrpActionProposal>()
        .Add("id", x => x.Id)
        .Add("need_by_date", x => x.NeedByDate)
        .Add("release_order_by_date", x => x.ReleaseOrderByDate)
        .Add("suggested_order_qty", x => x.SuggestedOrderQty)
        .Add("net_requirement_qty", x => x.NetRequirementQty)
        .Add("gross_requirement_qty", x => x.GrossRequirementQty)
        .Add("proposal_type", x => x.ProposalType)
        .Add("status", x => x.Status)
        .Add("low_level_code", x => x.LowLevelCode)
        .Add("created_at", x => x.CreatedAt);
}
