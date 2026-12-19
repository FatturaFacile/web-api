// <copyright file="PrintTemplateSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A print template as the list shows it.</summary>
public record PrintTemplateSummaryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name, translated for a system template.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description, translated for a system template.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the sheet format.</summary>
    public string PageSize { get; init; } = string.Empty;

    /// <summary>Gets the width of a custom label in millimetres.</summary>
    public decimal? CustomWidthMm { get; init; }

    /// <summary>Gets the height of a custom label in millimetres.</summary>
    public decimal? CustomHeightMm { get; init; }

    /// <summary>Gets the orientation.</summary>
    public string Orientation { get; init; } = string.Empty;

    /// <summary>Gets the letterhead profile.</summary>
    public Guid? LetterheadProfileId { get; init; }

    /// <summary>Gets a value indicating whether the template is the default of its document type.</summary>
    public bool IsDefaultForTenant { get; init; }

    /// <summary>Gets a value indicating whether the template is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the template is a read-only system template.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets the number of the current version.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets when the template was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
