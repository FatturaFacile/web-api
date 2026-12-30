// <copyright file="BeekeepingVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// The closed value lists of the beekeeping module, as stored and exchanged by the API.
/// </summary>
public static class BeekeepingVocabulary
{
    /// <summary>Gets the countries.</summary>
    public static IReadOnlyList<string> Countries { get; } = ["IT", "CH"];

    /// <summary>Gets the apiary types.</summary>
    public static IReadOnlyList<string> ApiaryTypes { get; } = ["stationary", "nomadic"];

    /// <summary>Gets the hive types.</summary>
    public static IReadOnlyList<string> HiveTypes { get; } = ["dadant_blatt", "langstroth", "top_bar", "nucleus", "mating_nucleus"];

    /// <summary>Gets the colony origins.</summary>
    public static IReadOnlyList<string> HiveOrigins { get; } = ["swarm_capture", "split", "purchase"];

    /// <summary>Gets the colony statuses.</summary>
    public static IReadOnlyList<string> HiveStatuses { get; } = ["active", "orphaned", "queenless_cell", "united", "dead", "sold"];

    /// <summary>Gets the queen statuses.</summary>
    public static IReadOnlyList<string> QueenStatuses { get; } = ["present_laying", "virgin", "supersedure", "missing"];

    /// <summary>Gets the queen genetic lines.</summary>
    public static IReadOnlyList<string> GeneticLines { get; } = ["ligustica", "carnica", "buckfast", "mellifera", "hybrid"];

    /// <summary>Gets the botanical origins of honey.</summary>
    public static IReadOnlyList<string> BotanicalOrigins { get; } = ["acacia", "chestnut", "linden", "alpine_rhododendron", "wildflower", "citrus", "sulla", "eucalyptus", "honeydew"];

    /// <summary>Gets the movement kinds.</summary>
    public static IReadOnlyList<string> MovementKinds { get; } = ["nomadism", "sale", "purchase"];

    /// <summary>Gets the movement subjects.</summary>
    public static IReadOnlyList<string> MovementSubjects { get; } = ["hives", "swarms", "nuclei", "queens"];

    /// <summary>Gets the movement statuses.</summary>
    public static IReadOnlyList<string> MovementStatuses { get; } = ["planned", "in_transit", "completed", "cancelled"];

    /// <summary>Gets the product kinds.</summary>
    public static IReadOnlyList<string> ProductKinds { get; } = ["honey", "beeswax", "propolis", "royal_jelly", "live_bees", "non_food"];

    /// <summary>Gets the sale channels.</summary>
    public static IReadOnlyList<string> SaleChannels { get; } = ["direct", "wholesale"];

    /// <summary>Gets the tax regimes.</summary>
    public static IReadOnlyList<string> TaxRegimes { get; } = ["special_agricultural", "exemption", "ordinary", "standard"];

    /// <summary>Gets the feeding types.</summary>
    public static IReadOnlyList<string> FeedingTypes { get; } = ["syrup", "candy"];

    /// <summary>Gets the varroa count types.</summary>
    public static IReadOnlyList<string> VarroaCountTypes { get; } = ["natural", "post_treatment"];

    /// <summary>Gets the jar formats in grams.</summary>
    public static IReadOnlyList<int> JarFormatsG { get; } = [250, 500, 1000];

    /// <summary>Gets the veterinary products with their active substance and proposed withdrawal days.</summary>
    public static IReadOnlyList<(string Product, string Substance, int WithdrawalDays)> TreatmentProducts { get; } =
    [
        ("oxalic_acid_sublimated", "oxalic_acid", 0),
        ("oxalic_acid_trickled", "oxalic_acid", 0),
        ("thymol", "thymol", 0),
        ("formic_acid", "formic_acid", 0),
        ("amitraz", "amitraz", 30),
        ("flumethrin", "flumethrin", 30),
        ("tau_fluvalinate", "tau_fluvalinate", 30),
        ("brood_interruption", "biotechnical", 0),
    ];

    /// <summary>Determines whether a hive type is a nucleus.</summary>
    /// <param name="hiveType">The hive type.</param>
    /// <returns><see langword="true"/> for a nucleus or a mating nucleus.</returns>
    public static bool IsNucleusType(string hiveType) =>
        string.Equals(hiveType, "nucleus", StringComparison.Ordinal) || string.Equals(hiveType, "mating_nucleus", StringComparison.Ordinal);

    /// <summary>Determines whether a colony no longer stands in its apiary.</summary>
    /// <param name="status">The colony status.</param>
    /// <returns><see langword="true"/> for a dead, sold or united colony.</returns>
    public static bool IsGoneStatus(string status) =>
        string.Equals(status, "dead", StringComparison.Ordinal)
        || string.Equals(status, "sold", StringComparison.Ordinal)
        || string.Equals(status, "united", StringComparison.Ordinal);
}
