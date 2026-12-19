// <copyright file="SignPublicSigningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A recipient signs the document.</summary>
/// <param name="Token">The token of the link.</param>
/// <param name="ConsentTerms">Whether the terms were accepted.</param>
/// <param name="ConsentLegal">Whether the legal effect was accepted.</param>
/// <param name="SignatureMethod">How the recipient signs: typed, drawn or click.</param>
/// <param name="SignatureData">The typed name or the drawn signature (PNG data URI).</param>
/// <param name="Otp">The one-time code.</param>
/// <param name="Identity">The identity document and the fiscal identifiers.</param>
/// <param name="Ip">The network address of the visitor.</param>
/// <param name="UserAgent">The browser of the visitor.</param>
public sealed record SignPublicSigningCommand(
    string? Token,
    bool? ConsentTerms,
    bool? ConsentLegal,
    string? SignatureMethod,
    string? SignatureData,
    string? Otp,
    IReadOnlyDictionary<string, string?>? Identity,
    string? Ip,
    string? UserAgent) : ICommand<SignatureSignResultDto>;
