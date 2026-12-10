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
}
