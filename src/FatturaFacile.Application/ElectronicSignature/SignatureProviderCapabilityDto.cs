// <copyright file="SignatureProviderCapabilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What a signature provider can do and whether this platform can run it.</summary>
/// <param name="Provider">The provider.</param>
/// <param name="Levels">The tiers it can issue.</param>
/// <param name="Jurisdictions">The territories it serves.</param>
/// <param name="AuthMethods">The identity checks it can run.</param>
/// <param name="Available">Whether this platform has an adapter that runs it; only the built-in engine has.</param>
public sealed record SignatureProviderCapabilityDto(
    string Provider,
    IReadOnlyList<string> Levels,
    IReadOnlyList<string> Jurisdictions,
    IReadOnlyList<string> AuthMethods,
    bool Available);
