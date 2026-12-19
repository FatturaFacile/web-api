// <copyright file="SignatureChallengeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The identity check that was started for a recipient.</summary>
/// <param name="Type">The kind of check: none or otp.</param>
/// <param name="ExpiresAt">When the code expires.</param>
/// <param name="Channel">How the code was sent.</param>
/// <param name="SandboxCode">The code itself, for test signatures only.</param>
public sealed record SignatureChallengeDto(string Type, DateTime? ExpiresAt, string? Channel, string? SandboxCode);
