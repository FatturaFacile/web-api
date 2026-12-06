// <copyright file="SbcOmnichannelLead.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A omnichannel lead of the sales bounded context (table "sbc_omnichannel_leads").
/// </summary>
public sealed class SbcOmnichannelLead : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the duplicate of identifier.
    /// </summary>
    public Guid? DuplicateOfId { get; init; }

    /// <summary>
    /// Gets the converted dossier identifier.
    /// </summary>
    public Guid? ConvertedDossierId { get; init; }

    /// <summary>
    /// Gets the lead code.
    /// </summary>
    public string LeadCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the source channel.
    /// </summary>
    public string SourceChannel { get; init; } = string.Empty;

    /// <summary>
    /// Gets the full name.
    /// </summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public string? CompanyName { get; init; }

    /// <summary>
    /// Gets the email.
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Gets the phone.
    /// </summary>
    public string? Phone { get; init; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Gets the fiscal identifier.
    /// </summary>
    public string? FiscalIdentifier { get; init; }

    /// <summary>
    /// Gets the dedup hash.
    /// </summary>
    public string DedupHash { get; init; } = string.Empty;

    /// <summary>
    /// Gets or initializes a value indicating whether the record is duplicate.
    /// </summary>
    public bool IsDuplicate { get; init; }

    /// <summary>
    /// Gets the demographic score.
    /// </summary>
    public int DemographicScore { get; init; }

    /// <summary>
    /// Gets the behavioral score.
    /// </summary>
    public int BehavioralScore { get; init; }

    /// <summary>
    /// Gets the firmographic score.
    /// </summary>
    public int FirmographicScore { get; init; }

    /// <summary>
    /// Gets the total score.
    /// </summary>
    public int TotalScore { get; init; }

    /// <summary>
    /// Gets the lifecycle stage.
    /// </summary>
    public string LifecycleStage { get; init; } = string.Empty;

    /// <summary>
    /// Gets the assigned rep name.
    /// </summary>
    public string? AssignedRepName { get; init; }

    /// <summary>
    /// Gets the assigned territory.
    /// </summary>
    public string? AssignedTerritory { get; init; }

    /// <summary>
    /// Gets the routing rule applied.
    /// </summary>
    public string? RoutingRuleApplied { get; init; }

    /// <summary>
    /// Gets the UTM metadata.
    /// </summary>
    public string? UtmMetadata { get; init; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
