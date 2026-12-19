// <copyright file="SignatureVerificationTimestampDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The trusted time stamp of a signed document.</summary>
/// <param name="Provider">The time stamp authority.</param>
/// <param name="Qualified">Whether the time stamp is qualified.</param>
/// <param name="IssuedAt">When it was issued.</param>
public sealed record SignatureVerificationTimestampDto(string? Provider, bool Qualified, string? IssuedAt);
