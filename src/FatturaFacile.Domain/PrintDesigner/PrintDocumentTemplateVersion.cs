// <copyright file="PrintDocumentTemplateVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The immutable snapshot of a print template at one of its versions.</summary>
public sealed class PrintDocumentTemplateVersion : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the template.</summary>
    public Guid TemplateId { get; set; }

    /// <summary>Gets or sets the number of the version.</summary>
    public int VersionNumber { get; set; }

    /// <summary>Gets or sets the JSON layout schema.</summary>
    public string LayoutSchemaJson { get; set; } = /*lang=json,strict*/ "{\"elements\":[]}";

    /// <summary>Gets or sets the print stylesheet.</summary>
    public string? CssPrintStyles { get; set; }

    /// <summary>Gets or sets the JSON list of the protected zones.</summary>
    public string? ProtectedZonesSnapshotJson { get; set; }

    /// <summary>Gets or sets the JSON object with the sheet of the template.</summary>
    public string? GeometrySnapshotJson { get; set; }

    /// <summary>Gets or sets what changed.</summary>
    public string? ChangeSummary { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
