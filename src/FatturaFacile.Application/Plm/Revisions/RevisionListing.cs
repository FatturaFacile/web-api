// <copyright file="RevisionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>The grid columns.</summary>
public static class RevisionListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ItemRevision> Columns { get; } = new GridColumnMap<ItemRevision>()
        .Add("id", x => x.Id)
        .Add("revision", x => x.Revision)
        .Add("status", x => x.Status)
        .Add("lifecycle_state", x => x.LifecycleState)
        .Add("engineering_part_number", x => x.EngineeringPartNumber)
        .Add("effective_from", x => x.EffectiveFrom)
        .Add("created_at", x => x.CreatedAt);
}
