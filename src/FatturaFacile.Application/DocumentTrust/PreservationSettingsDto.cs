// <copyright file="PreservationSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The settings of the preservation archive: the years each class of document is kept and the time stamp authority.</summary>
public sealed record PreservationSettingsDto
{
    /// <summary>Gets the years each class is kept: the configured years, or the default.</summary>
    public required IReadOnlyDictionary<string, int> RetentionYears { get; init; }

    /// <summary>Gets the years the company configured, by class.</summary>
    public required IReadOnlyDictionary<string, int> ConfiguredYears { get; init; }

    /// <summary>Gets the years of a class the company did not configure.</summary>
    public int DefaultYears { get; init; }

    /// <summary>Gets a value indicating whether the accountant confirmed the retention years.</summary>
    public bool ConfirmedByAccountant { get; init; }

    /// <summary>Gets when the confirmation was recorded.</summary>
    public DateTime? RetentionConfirmedAt { get; init; }

    /// <summary>Gets who recorded the confirmation.</summary>
    public Guid? RetentionConfirmedBy { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the time stamp authority.</summary>
    public required PreservationTimestampSettingsDto Timestamp { get; init; }
}
