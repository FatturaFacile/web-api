// <copyright file="DataSensitivityClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The sensitivity class of the data of an AI execution (Laravel "DataSensitivityClass").
/// </summary>
public static class DataSensitivityClasses
{
    /// <summary>Public data.</summary>
    public const string Public = "public";

    /// <summary>Internal data.</summary>
    public const string Internal = "internal";

    /// <summary>Confidential data.</summary>
    public const string Confidential = "confidential";

    /// <summary>HR, health or legal data.</summary>
    public const string RestrictedHrHealthLegal = "restricted_hr_health_legal";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every class.</summary>
    public static IReadOnlyList<string> All { get; } = [Public, Internal, Confidential, RestrictedHrHealthLegal];

    /// <summary>Gets the rank of a class: the higher, the more sensitive.</summary>
    /// <param name="value">The class.</param>
    /// <returns>0 for public, 1 internal, 2 confidential, 3 restricted; -1 for an unknown value.</returns>
    public static int Level(string? value) => value switch
    {
        Public => 0,
        Internal => 1,
        Confidential => 2,
        RestrictedHrHealthLegal => 3,
        _ => -1,
    };

    /// <summary>Determines whether the data of a class may only reach a sovereign route (confidential and above).</summary>
    /// <param name="value">The class.</param>
    /// <returns>True for confidential and restricted data.</returns>
    public static bool RequiresSovereignRoute(string? value) => Level(value) >= Level(Confidential);

    /// <summary>Gets the more sensitive of two classes.</summary>
    /// <param name="first">The first class.</param>
    /// <param name="second">The second class.</param>
    /// <returns>The class with the higher rank; the first one when they are equal.</returns>
    public static string Highest(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return Level(first) >= Level(second) ? first : second;
    }
}
