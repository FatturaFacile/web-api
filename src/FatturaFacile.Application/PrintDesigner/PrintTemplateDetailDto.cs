// <copyright file="PrintTemplateDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A print template with its layout, protected zones, version history and compliance badges.</summary>
public sealed record PrintTemplateDetailDto : PrintTemplateSummaryDto
{
    /// <summary>Gets the layout schema.</summary>
    public JsonElement LayoutSchemaJson { get; init; }

    /// <summary>Gets the print stylesheet.</summary>
    public string? CssPrintStyles { get; init; }

    /// <summary>Gets who created the template.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets who changed the template last.</summary>
    public Guid? UpdatedBy { get; init; }

    /// <summary>Gets when the template was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the compliance badges.</summary>
    public PrintComplianceBadges Compliance { get; init; } = new(SixCertified: false, FatturaPaCompliant: false);

    /// <summary>Gets the protected zones.</summary>
    public IReadOnlyList<PrintTemplateZoneDto> ProtectedZones { get; init; } = [];

    /// <summary>Gets the version history, newest first.</summary>
    public IReadOnlyList<PrintTemplateVersionDto> Versions { get; init; } = [];

    /// <summary>Gets the tree of the binding fields of the document type; only the detail route sends it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PrintBindingCategoryDto>? BindingFields { get; init; }
}
