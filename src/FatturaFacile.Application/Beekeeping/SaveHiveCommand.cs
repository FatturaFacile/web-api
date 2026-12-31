// <copyright file="SaveHiveCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Creates or partially updates a hive or nucleus.
/// </summary>
public sealed record SaveHiveCommand : ICommand<HiveDto>
{
    /// <summary>Gets or initializes the hive when updating; <see langword="null"/> when creating.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets or initializes the apiary.</summary>
    public Optional<Guid?> ApiaryId { get; init; }

    /// <summary>Gets or initializes the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets or initializes the hive type.</summary>
    public Optional<string?> HiveType { get; init; }

    /// <summary>Gets or initializes the origin.</summary>
    public Optional<string?> Origin { get; init; }

    /// <summary>Gets or initializes the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets or initializes the queen year.</summary>
    public Optional<int?> QueenYear { get; init; }

    /// <summary>Gets or initializes whether the queen is clipped.</summary>
    public Optional<bool?> QueenClipped { get; init; }

    /// <summary>Gets or initializes the genetic line.</summary>
    public Optional<string?> QueenGeneticLine { get; init; }

    /// <summary>Gets or initializes the breeder.</summary>
    public Optional<string?> QueenBreeder { get; init; }

    /// <summary>Gets or initializes the pedigree reference.</summary>
    public Optional<string?> QueenPedigreeRef { get; init; }

    /// <summary>Gets or initializes the queen status.</summary>
    public Optional<string?> QueenStatus { get; init; }

    /// <summary>Gets or initializes the brood frames.</summary>
    public Optional<int?> BroodFrames { get; init; }

    /// <summary>Gets or initializes the store frames.</summary>
    public Optional<int?> StoreFrames { get; init; }

    /// <summary>Gets or initializes the supers.</summary>
    public Optional<int?> SupersCount { get; init; }

    /// <summary>Gets or initializes the strength score.</summary>
    public Optional<int?> StrengthScore { get; init; }

    /// <summary>Gets or initializes the temperament.</summary>
    public Optional<string?> Temperament { get; init; }

    /// <summary>Gets or initializes the installation date.</summary>
    public Optional<DateOnly?> InstalledOn { get; init; }

    /// <summary>Gets or initializes the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
