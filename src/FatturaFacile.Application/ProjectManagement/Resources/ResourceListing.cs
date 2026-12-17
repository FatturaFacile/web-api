// <copyright file="ResourceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>The grid columns of the resources.</summary>
public static class ResourceListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PrjResource> Columns { get; } = new GridColumnMap<PrjResource>()
        .Add("id", x => x.Id)
        .Add("user_id", x => x.UserId)
        .Add("name", x => x.Name)
        .Add("internal_hourly_cost", x => x.InternalHourlyCost)
        .Add("billing_hourly_rate", x => x.BillingHourlyRate)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);
}
