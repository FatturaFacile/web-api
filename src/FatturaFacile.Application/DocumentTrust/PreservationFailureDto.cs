// <copyright file="PreservationFailureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A file, or the manifest, that failed an integrity check.</summary>
/// <param name="Sequence">The position of the file in the package; none for the manifest.</param>
/// <param name="FileName">The file name; none for the manifest.</param>
/// <param name="Reason">Why it failed: manifest_mismatch, missing or hash_mismatch.</param>
public sealed record PreservationFailureDto(int? Sequence, string? FileName, string Reason);
