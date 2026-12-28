// <copyright file="HiveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A hive or nucleus with its queen, alerts and withdrawal lock.
/// </summary>
public sealed record HiveDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the apiary identifier.</summary>
    public Guid ApiaryId { get; init; }

    /// <summary>Gets or initializes the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets or initializes the QR token.</summary>
    public string QrToken { get; init; } = string.Empty;

    /// <summary>Gets or initializes the hive type.</summary>
    public string HiveType { get; init; } = string.Empty;

    /// <summary>Gets or initializes the origin.</summary>
    public string Origin { get; init; } = string.Empty;

    /// <summary>Gets or initializes the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether the hive is a nucleus.</summary>
    public bool IsNucleus { get; init; }

    /// <summary>Gets or initializes the queen year.</summary>
    public int? QueenYear { get; init; }

    /// <summary>Gets or initializes the queen marking colour.</summary>
    public string? QueenMarkingColor { get; init; }

    /// <summary>Gets or initializes a value indicating whether the queen is clipped.</summary>
    public bool QueenClipped { get; init; }

    /// <summary>Gets or initializes the genetic line.</summary>
    public string? QueenGeneticLine { get; init; }

    /// <summary>Gets or initializes the breeder.</summary>
    public string? QueenBreeder { get; init; }

    /// <summary>Gets or initializes the pedigree reference.</summary>
    public string? QueenPedigreeRef { get; init; }

    /// <summary>Gets or initializes the queen status.</summary>
    public string QueenStatus { get; init; } = string.Empty;

    /// <summary>Gets or initializes the brood frames.</summary>
    public int BroodFrames { get; init; }

    /// <summary>Gets or initializes the store frames.</summary>
    public int StoreFrames { get; init; }

    /// <summary>Gets or initializes the honey supers.</summary>
    public int SupersCount { get; init; }

    /// <summary>Gets or initializes the strength score.</summary>
    public int StrengthScore { get; init; }

    /// <summary>Gets or initializes the temperament.</summary>
    public string? Temperament { get; init; }

    /// <summary>Gets or initializes the installation date.</summary>
    public DateOnly? InstalledOn { get; init; }

    /// <summary>Gets or initializes the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets or initializes the apiary.</summary>
    public HiveApiaryDto? Apiary { get; init; }

    /// <summary>Gets or initializes the withdrawal lock of today.</summary>
    public HiveLockDto? WithdrawalLock { get; init; }

    /// <summary>Gets or initializes the colony alerts.</summary>
    public IReadOnlyList<string> Alerts { get; init; } = [];
}
