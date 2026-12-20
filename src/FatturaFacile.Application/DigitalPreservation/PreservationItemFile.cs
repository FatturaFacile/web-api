// <copyright file="PreservationItemFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The file of a preserved document as the vault holds it now.</summary>
/// <param name="Content">The bytes, when the file is there and still has the sealed hash; empty otherwise.</param>
/// <param name="Failure">Why the file is not intact: missing or hash_mismatch; <see langword="null"/> when it is intact.</param>
public sealed record PreservationItemFile(ReadOnlyMemory<byte> Content, string? Failure)
{
    /// <summary>Gets a value indicating whether the file is there and still has the sealed hash.</summary>
    public bool IsIntact => Failure is null;
}
