// <copyright file="DmsVersionVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The result of checking the vault file of a version against the hash recorded when it was stored.</summary>
/// <param name="RecordedSha256">The SHA-256 recorded when the file was stored.</param>
/// <param name="CurrentSha256">The SHA-256 of the file in the vault now; empty when the file is missing or cannot be decrypted.</param>
/// <param name="IsIntact">True when the two hashes are the same.</param>
public sealed record DmsVersionVerificationDto(string RecordedSha256, string? CurrentSha256, bool IsIntact);
