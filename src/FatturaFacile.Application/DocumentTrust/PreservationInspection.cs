// <copyright file="PreservationInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>What an integrity check of a package found.</summary>
/// <param name="ManifestOk">True when the manifest still matches the hash of the package and its documents.</param>
/// <param name="CheckedItems">How many files were checked.</param>
/// <param name="Failures">The manifest and the files that failed.</param>
/// <param name="Files">The files that are intact.</param>
public sealed record PreservationInspection(
    bool ManifestOk,
    int CheckedItems,
    IReadOnlyList<PreservationFailureDto> Failures,
    IReadOnlyList<PreservationInspectedFile> Files)
{
    /// <summary>Gets a value indicating whether the package is intact.</summary>
    public bool IsIntact => Failures.Count == 0;
}
