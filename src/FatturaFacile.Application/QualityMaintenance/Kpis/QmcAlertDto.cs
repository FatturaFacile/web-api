// <copyright file="QmcAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Something that needs attention now.</summary>
public sealed record QmcAlertDto
{
    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets the record.</summary>
    public Guid ReferenceId { get; init; }

    /// <summary>Gets its number or name.</summary>
    public string? ReferenceLabel { get; init; }

    /// <summary>Gets the day concerned.</summary>
    public DateOnly? DueDate { get; init; }
}
