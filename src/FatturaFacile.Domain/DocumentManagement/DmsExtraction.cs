// <copyright file="DmsExtraction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>The fields a driver proposed for one version of a document, waiting for a person to confirm them.</summary>
public sealed class DmsExtraction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the version the fields come from.</summary>
    public Guid DocumentVersionId { get; set; }

    /// <summary>Gets or sets the state, see <see cref="DmsExtractionStatuses"/>.</summary>
    public string Status { get; set; } = DmsExtractionStatuses.Proposed;

    /// <summary>Gets or sets the driver that proposed the fields.</summary>
    public string Driver { get; set; } = string.Empty;

    /// <summary>Gets or sets the proposed fields as a JSON object.</summary>
    public string ProposedFieldsJson { get; set; } = "{}";

    /// <summary>Gets or sets the fields a person confirmed, as a JSON object.</summary>
    public string? ConfirmedFieldsJson { get; set; }

    /// <summary>Gets or sets why the driver failed.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Gets or sets when a person decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
