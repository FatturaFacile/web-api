// <copyright file="PreservationVerificationTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>What starts the integrity check of a package.</summary>
public static class PreservationVerificationTriggers
{
    /// <summary>A person asked for the check.</summary>
    public const string Manual = "manual";

    /// <summary>The export of the package ran the check first.</summary>
    public const string Export = "export";

    /// <summary>A periodic check of a digital preservation batch ran it.</summary>
    public const string Periodic = "periodic";
}
