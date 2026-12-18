// <copyright file="BillingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The grid columns of the billing lists.</summary>
public static class BillingListing
{
    /// <summary>Gets the columns of billing events.</summary>
    public static GridColumnMap<PrjBillingEvent> Events { get; } = new GridColumnMap<PrjBillingEvent>()
        .Add("id", x => x.Id)
        .Add("event_type", x => x.EventType)
        .Add("billing_amount", x => x.BillingAmount)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);
}
