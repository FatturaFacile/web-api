// <copyright file="OptOutListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// The columns of the opt-out registry the grid can sort, filter and group by.
/// </summary>
public static class OptOutListing
{
    /// <summary>Gets the columns of the registry.</summary>
    public static GridColumnMap<AiOptOut> Columns { get; } = new GridColumnMap<AiOptOut>()
        .Add("id", o => o.Id)
        .Add("subject_type", o => o.SubjectType)
        .Add("subject_id", o => o.SubjectId)
        .Add("reason", o => o.Reason)
        .Add("opted_out_by", o => o.OptedOutBy)
        .Add("opted_out_at", o => o.OptedOutAt)
        .Add("revoked_at", o => o.RevokedAt);
}
