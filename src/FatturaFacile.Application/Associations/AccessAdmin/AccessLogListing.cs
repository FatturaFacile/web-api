// <copyright file="AccessLogListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>The columns of the access log grid.</summary>
public static class AccessLogListing
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<AssociationAccessLog> Columns { get; } = new GridColumnMap<AssociationAccessLog>()
        .Add("occurred_at", x => x.OccurredAt)
        .Add("decision", x => x.Decision)
        .Add("direction", x => x.Direction)
        .Add("reason_code", x => x.ReasonCode)
        .Add("area_id", x => x.AreaId)
        .Add("member_id", x => x.MemberId);
}
