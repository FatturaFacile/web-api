// <copyright file="PreservationFailureReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Why a manifest or a file fails an integrity check.</summary>
public static class PreservationFailureReasons
{
    /// <summary>The manifest no longer matches the hash of the package or its documents.</summary>
    public const string ManifestMismatch = "manifest_mismatch";

    /// <summary>The file is not in the vault.</summary>
    public const string Missing = "missing";

    /// <summary>The file no longer has the hash that was sealed.</summary>
    public const string HashMismatch = "hash_mismatch";
}
