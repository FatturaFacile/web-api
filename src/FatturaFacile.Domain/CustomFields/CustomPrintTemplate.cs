// <copyright file="CustomPrintTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomFields;

/// <summary>
/// A print (PDF) template of invoices, quotes or delivery notes. Rows without a company are the read only system
/// templates every company sees. The JSON columns hold data only: nothing in them is ever executed.
/// </summary>
public sealed class CustomPrintTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the company that owns the template, or <see langword="null"/> for a system template.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document type: invoice, quote or delivery_note.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the code, unique per company and document type.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name (a translation key for the system templates).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description (a translation key for the system templates).</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the language the template applies to, or <see langword="null"/> for any.</summary>
    public string? Language { get; set; }

    /// <summary>Gets or sets the brand the template applies to.</summary>
    public string? Brand { get; set; }

    /// <summary>Gets or sets the product line the template applies to.</summary>
    public string? ProductLine { get; set; }

    /// <summary>Gets or sets the sheet: A4, A5, Letter or Legal.</summary>
    public string PageFormat { get; set; } = "A4";

    /// <summary>Gets or sets the orientation: portrait or landscape.</summary>
    public string Orientation { get; set; } = "portrait";

    /// <summary>Gets or sets the margins in millimetres as JSON.</summary>
    public string? MarginsJson { get; set; }

    /// <summary>Gets or sets the fonts as JSON.</summary>
    public string? FontsJson { get; set; }

    /// <summary>Gets or sets the colours as JSON.</summary>
    public string? PaletteJson { get; set; }

    /// <summary>Gets or sets the ordered blocks as a JSON array.</summary>
    public string BlocksJson { get; set; } = "[]";

    /// <summary>Gets or sets the custom style sheet (sanitised before any use).</summary>
    public string? CustomCss { get; set; }

    /// <summary>Gets or sets a value indicating whether the template is the default of its scope.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets a value indicating whether this is a system template.</summary>
    public bool IsSystem { get; set; }

    /// <summary>Gets or sets a value indicating whether the template can be used.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the version, raised by every change.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
