// <copyright file="AccessDeviceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>The grid columns of the readers.</summary>
public static class AccessDeviceListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<AssociationAccessDevice> Columns { get; } = new GridColumnMap<AssociationAccessDevice>()
        .Add("name", x => x.Name)
        .Add("direction", x => x.Direction)
        .Add("is_active", x => x.IsActive)
        .Add("area_id", x => x.AreaId)
        .Add("last_seen_at", x => x.LastSeenAt)
        .Add("created_at", x => x.CreatedAt);
}
