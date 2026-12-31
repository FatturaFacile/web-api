// <copyright file="ArtifactVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The verification of a stored document: integrity of the stored bytes and basic structure, not PDF/A conformance.</summary>
/// <param name="Profile">What was verified.</param>
/// <param name="Compliant">Whether every check passed.</param>
/// <param name="Checks">The checks.</param>
/// <param name="VerifiedBy">The method.</param>
public sealed record ArtifactVerificationDto(string Profile, bool Compliant, IReadOnlyList<ArtifactCheckDto> Checks, string? VerifiedBy);
