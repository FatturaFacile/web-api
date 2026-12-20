// <copyright file="PreservationProcedureDossier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>A versioned dossier that describes the preservation procedure of a company (the Swiss GeBueV procedure documentation).</summary>
public sealed class PreservationProcedureDossier : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the version, from 1, unique in the company.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description of the organisation.</summary>
    public string OrganisationDescription { get; set; } = string.Empty;

    /// <summary>Gets or sets the responsibilities.</summary>
    public string Responsibilities { get; set; } = string.Empty;

    /// <summary>Gets or sets the description of the process.</summary>
    public string ProcessDescription { get; set; } = string.Empty;

    /// <summary>Gets or sets the technical description.</summary>
    public string TechnicalDescription { get; set; } = string.Empty;

    /// <summary>Gets or sets the security measures.</summary>
    public string SecurityMeasures { get; set; } = string.Empty;

    /// <summary>Gets or sets the policy of the periodic checks.</summary>
    public string PeriodicCheckPolicy { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day the dossier applies.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the state, one of <see cref="PreservationDossierStatuses"/>.</summary>
    public string Status { get; set; } = PreservationDossierStatuses.Draft;

    /// <summary>Gets or sets the SHA-256 of the content of the dossier.</summary>
    public string ContentSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets who approved the dossier.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the dossier was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
