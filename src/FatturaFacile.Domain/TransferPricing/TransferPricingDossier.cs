// <copyright file="TransferPricingDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>
/// The benefit test dossier of a run or of a fiscal year: the Italian country file and the Swiss ESTV dossier. The dossier
/// of an approved run is locked with the run.
/// </summary>
public sealed class TransferPricingDossier : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the documented run; <see langword="null"/> for a fiscal year.</summary>
    public Guid? RunId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the scope: a run or a fiscal year.</summary>
    public string Scope { get; set; } = TransferPricingDossierVocabulary.RunScope;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = TransferPricingDossierVocabulary.Generated;

    /// <summary>Gets or sets the Italian country file as JSON.</summary>
    public string ItCountryFileJson { get; set; } = "{}";

    /// <summary>Gets or sets the Swiss dossier as JSON.</summary>
    public string ChEstvDossierJson { get; set; } = "{}";

    /// <summary>Gets or sets the invoice schedule, the contracts and the runs as JSON.</summary>
    public string BenefitTestEvidenceJson { get; set; } = "{}";

    /// <summary>Gets or sets the SHA-256 of the two dossiers, which fixes the evidence.</summary>
    public string Checksum { get; set; } = string.Empty;

    /// <summary>Gets or sets when the content was generated.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>Gets or sets who verified the dossier.</summary>
    public Guid? VerifiedBy { get; set; }

    /// <summary>Gets or sets when the dossier was verified.</summary>
    public DateTime? VerifiedAt { get; set; }

    /// <summary>Gets or sets the note of the verification.</summary>
    public string? VerificationNote { get; set; }

    /// <summary>Gets or sets when the dossier was locked.</summary>
    public DateTime? LockedAt { get; set; }

    /// <summary>Gets or sets the concurrency version.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Assigns the owning tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
