// <copyright file="PreservationVerificationResults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The results of an integrity check of a package.</summary>
public static class PreservationVerificationResults
{
    /// <summary>Every file and the manifest are intact.</summary>
    public const string Passed = "passed";

    /// <summary>A file or the manifest changed or is missing.</summary>
    public const string Failed = "failed";
}
