// <copyright file="DunningDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>A Swiss debt enforcement request (Betreibungsbegehren) dossier; the Laravel table "dc_dossiers".</summary>
public sealed class DunningDossier : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number, "BB-yyyy-nnnnn".</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the debtor.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the claim.</summary>
    public decimal Principal { get; set; }

    /// <summary>Gets or sets the default interest.</summary>
    public decimal Interest { get; set; }

    /// <summary>Gets or sets the dunning costs.</summary>
    public decimal Fee { get; set; }

    /// <summary>Gets or sets the total claimed.</summary>
    public decimal Total { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="DunningDossierStatuses"/>.</summary>
    public string Status { get; set; } = DunningDossierStatuses.Generated;

    /// <summary>Gets or sets the competent enforcement office.</summary>
    public Guid? OfficeId { get; set; }

    /// <summary>Gets or sets the JSON copy of the office as it was when the dossier was generated.</summary>
    public string? OfficeSnapshot { get; set; }

    /// <summary>Gets or sets the JSON list of the open items of the claim.</summary>
    public string ReceivableItemIds { get; set; } = "[]";

    /// <summary>Gets or sets the JSON copy of the creditor, the debtor, the claims and the notices.</summary>
    public string? Snapshot { get; set; }

    /// <summary>Gets or sets the language of the request.</summary>
    public string Locale { get; set; } = "de";

    /// <summary>Gets or sets when the dossier was generated.</summary>
    public DateTime? GeneratedAt { get; set; }

    /// <summary>Gets or sets when the dossier was submitted to the enforcement office.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the reference the submission channel gave to the request.</summary>
    public string? SubmissionReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
