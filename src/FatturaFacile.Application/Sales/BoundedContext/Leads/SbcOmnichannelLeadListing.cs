// <copyright file="SbcOmnichannelLeadListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Leads;

/// <summary>
/// Listing rules of the omnichannel lead records: the grid columns and the order.
/// </summary>
public sealed class SbcOmnichannelLeadListing : ISbcListing<SbcOmnichannelLead>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcOmnichannelLead> Columns { get; } = new GridColumnMap<SbcOmnichannelLead>()
        .Add("id", e => e.Id)
        .Add("duplicate_of_id", e => e.DuplicateOfId)
        .Add("converted_dossier_id", e => e.ConvertedDossierId)
        .Add("lead_code", e => e.LeadCode)
        .Add("source_channel", e => e.SourceChannel)
        .Add("full_name", e => e.FullName)
        .Add("company_name", e => e.CompanyName)
        .Add("email", e => e.Email)
        .Add("phone", e => e.Phone)
        .Add("country", e => e.Country)
        .Add("fiscal_identifier", e => e.FiscalIdentifier)
        .Add("dedup_hash", e => e.DedupHash)
        .Add("is_duplicate", e => e.IsDuplicate)
        .Add("demographic_score", e => e.DemographicScore)
        .Add("behavioral_score", e => e.BehavioralScore)
        .Add("firmographic_score", e => e.FirmographicScore)
        .Add("total_score", e => e.TotalScore)
        .Add("lifecycle_stage", e => e.LifecycleStage)
        .Add("assigned_rep_name", e => e.AssignedRepName)
        .Add("assigned_territory", e => e.AssignedTerritory)
        .Add("routing_rule_applied", e => e.RoutingRuleApplied)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcOmnichannelLead> Order(IQueryable<SbcOmnichannelLead> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
