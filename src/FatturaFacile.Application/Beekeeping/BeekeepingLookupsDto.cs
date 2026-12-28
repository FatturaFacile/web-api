// <copyright file="BeekeepingLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The reference data of the module.
/// </summary>
public sealed record BeekeepingLookupsDto
{
    /// <summary>Gets or initializes the countries.</summary>
    public IReadOnlyList<string> Countries { get; init; } = [];

    /// <summary>Gets or initializes the apiary types.</summary>
    public IReadOnlyList<string> ApiaryTypes { get; init; } = [];

    /// <summary>Gets or initializes the hive types.</summary>
    public IReadOnlyList<string> HiveTypes { get; init; } = [];

    /// <summary>Gets or initializes the hive origins.</summary>
    public IReadOnlyList<string> HiveOrigins { get; init; } = [];

    /// <summary>Gets or initializes the hive statuses.</summary>
    public IReadOnlyList<string> HiveStatuses { get; init; } = [];

    /// <summary>Gets or initializes the queen statuses.</summary>
    public IReadOnlyList<string> QueenStatuses { get; init; } = [];

    /// <summary>Gets or initializes the genetic lines.</summary>
    public IReadOnlyList<string> GeneticLines { get; init; } = [];

    /// <summary>Gets or initializes the botanical origins.</summary>
    public IReadOnlyList<string> BotanicalOrigins { get; init; } = [];

    /// <summary>Gets or initializes the treatment products.</summary>
    public IReadOnlyList<BeekeepingTreatmentProductDto> TreatmentProducts { get; init; } = [];

    /// <summary>Gets or initializes the movement kinds.</summary>
    public IReadOnlyList<string> MovementKinds { get; init; } = [];

    /// <summary>Gets or initializes the movement subjects.</summary>
    public IReadOnlyList<string> MovementSubjects { get; init; } = [];

    /// <summary>Gets or initializes the movement statuses.</summary>
    public IReadOnlyList<string> MovementStatuses { get; init; } = [];

    /// <summary>Gets or initializes the product kinds.</summary>
    public IReadOnlyList<string> ProductKinds { get; init; } = [];

    /// <summary>Gets or initializes the sale channels.</summary>
    public IReadOnlyList<string> SaleChannels { get; init; } = [];

    /// <summary>Gets or initializes the tax regimes.</summary>
    public IReadOnlyList<string> TaxRegimes { get; init; } = [];

    /// <summary>Gets or initializes the feeding types.</summary>
    public IReadOnlyList<string> FeedingTypes { get; init; } = [];

    /// <summary>Gets or initializes the varroa count types.</summary>
    public IReadOnlyList<string> VarroaCountTypes { get; init; } = [];

    /// <summary>Gets or initializes the queen colours by last digit of the year.</summary>
    public IReadOnlyDictionary<int, string> QueenColors { get; init; } = new Dictionary<int, string>();

    /// <summary>Gets or initializes the jar formats in grams.</summary>
    public IReadOnlyList<int> JarFormatsG { get; init; } = [];

    /// <summary>Gets or initializes the parameters.</summary>
    public BeekeepingParametersDto Parameters { get; init; } = new();
}
