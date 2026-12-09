// <copyright file="AuditListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// The columns of the audit trail grid: filtering, sorting and the distinct values of a column.
/// </summary>
public static class AuditListing
{
    /// <summary>Gets the columns of the grid.</summary>
    public static GridColumnMap<AiAuditTrail> Columns { get; } = new GridColumnMap<AiAuditTrail>()
        .Add("id", t => t.Id)
        .Add("sequence", t => t.Sequence)
        .Add("event_type", t => t.EventType)
        .Add("actor_user_id", t => t.ActorUserId)
        .Add("subject_type", t => t.SubjectType)
        .Add("subject_id", t => t.SubjectId)
        .Add("provider", t => t.Provider)
        .Add("model", t => t.Model)
        .Add("confidence", t => t.Confidence)
        .Add("created_at", t => t.CreatedAt);
}
