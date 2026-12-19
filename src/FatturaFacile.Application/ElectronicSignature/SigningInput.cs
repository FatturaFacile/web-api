// <copyright file="SigningInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What a recipient hands in to sign.</summary>
/// <param name="ConsentTerms">Whether the terms were accepted.</param>
/// <param name="ConsentLegal">Whether the legal effect was accepted.</param>
/// <param name="SignatureMethod">How the recipient signs: typed, drawn or click.</param>
/// <param name="SignatureData">The typed name or the drawn signature (PNG data URI).</param>
/// <param name="Otp">The one-time code, for a recipient who is identified by SMS.</param>
/// <param name="Identity">The identity document and the fiscal identifiers.</param>
public sealed record SigningInput(
    bool ConsentTerms,
    bool ConsentLegal,
    string SignatureMethod,
    string? SignatureData,
    string? Otp,
    IReadOnlyDictionary<string, string>? Identity);
