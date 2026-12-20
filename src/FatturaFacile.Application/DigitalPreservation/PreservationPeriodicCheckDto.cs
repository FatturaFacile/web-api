// <copyright file="PreservationPeriodicCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>A periodic check of a batch.</summary>
public sealed record PreservationPeriodicCheckDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the batch.</summary>
    public Guid BatchId { get; init; }

    /// <summary>Gets the kind of check.</summary>
    public string CheckType { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the batch passed.</summary>
    public bool Passed { get; init; }

    /// <summary>Gets how many files were checked.</summary>
    public int FilesChecked { get; init; }

    /// <summary>Gets how many files failed.</summary>
    public int FilesFailed { get; init; }

    /// <summary>Gets what the check found.</summary>
    public JsonElement Details { get; init; }

    /// <summary>Gets when the check ran.</summary>
    public DateTime PerformedAt { get; init; }

    /// <summary>Gets who ran the check.</summary>
    public Guid? PerformedBy { get; init; }
}
