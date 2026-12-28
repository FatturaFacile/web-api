// <copyright file="AssociationSponsorContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A sponsorship contract ("assoc_sponsor_contracts").</summary>
public sealed class AssociationSponsorContract : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the sponsor identifier.</summary>
    public Guid SponsorId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the agreed amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the what the sponsor receives.</summary>
    public string? Consideration { get; set; }

    /// <summary>Gets or sets the status ("draft", "active", "ended").</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid? CampaignId { get; set; }

    /// <summary>Gets or sets the invoice identifier.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the storage disk of the signed document.</summary>
    public string? Disk { get; set; }

    /// <summary>Gets or sets the storage path of the signed document.</summary>
    public string? Path { get; set; }

    /// <summary>Gets or sets the file name of the signed document.</summary>
    public string? OriginalName { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
