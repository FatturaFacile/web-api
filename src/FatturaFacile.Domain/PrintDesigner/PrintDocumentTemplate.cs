// <copyright file="PrintDocumentTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// A print template: the layout of a kind of document. The system templates have no tenant: every company reads them and none can write them, a
/// company copies one to change it.
/// </summary>
public sealed class PrintDocumentTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the letterhead profile.</summary>
    public Guid? LetterheadProfileId { get; set; }

    /// <summary>Gets or sets the name; for a system template the key of its translated name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the kind of document, see <see cref="PrintDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = PrintDocumentTypes.Invoice;

    /// <summary>Gets or sets the sheet format, see <see cref="PrintPageSizes"/>.</summary>
    public string PageSize { get; set; } = PrintPageSizes.A4;

    /// <summary>Gets or sets the width of a custom label in millimetres.</summary>
    public decimal? CustomWidthMm { get; set; }

    /// <summary>Gets or sets the height of a custom label in millimetres.</summary>
    public decimal? CustomHeightMm { get; set; }

    /// <summary>Gets or sets the orientation, see <see cref="PrintOrientations"/>.</summary>
    public string Orientation { get; set; } = PrintOrientations.Portrait;

    /// <summary>Gets or sets the JSON layout schema.</summary>
    public string LayoutSchemaJson { get; set; } = /*lang=json,strict*/ "{\"elements\":[]}";

    /// <summary>Gets or sets the print stylesheet.</summary>
    public string? CssPrintStyles { get; set; }

    /// <summary>Gets or sets a value indicating whether the template is the default of its document type.</summary>
    public bool IsDefaultForTenant { get; set; }

    /// <summary>Gets or sets a value indicating whether the template is a system template.</summary>
    public bool IsSystem { get; set; }

    /// <summary>Gets or sets the key of a system template.</summary>
    public string? SystemKey { get; set; }

    /// <summary>Gets or sets the number of the current version.</summary>
    public int VersionNumber { get; set; } = 1;

    /// <summary>Gets or sets a value indicating whether the template is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets a value indicating whether the template is read-only: a system template.</summary>
    public bool IsReadOnly => IsSystem || TenantId is null;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
