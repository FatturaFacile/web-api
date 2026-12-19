// <copyright file="RecordGraphometricSignatureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Records a signature written on a tablet in presence of an operator, and signs for the recipient.</summary>
/// <param name="EnvelopeId">The envelope.</param>
/// <param name="RecipientId">The recipient who writes.</param>
/// <param name="Strokes">The samples of the pen.</param>
/// <param name="Canvas">The writing area.</param>
/// <param name="Device">The device.</param>
/// <param name="Image">The picture of the signature (PNG data URI).</param>
/// <param name="ConsentTerms">Whether the terms were accepted.</param>
/// <param name="ConsentLegal">Whether the legal effect was accepted.</param>
/// <param name="Identity">The identity document and the fiscal code.</param>
/// <param name="Ip">The network address of the operator.</param>
/// <param name="UserAgent">The browser of the operator.</param>
public sealed record RecordGraphometricSignatureCommand(
    Guid EnvelopeId,
    Guid RecipientId,
    IReadOnlyList<GraphometricPoint>? Strokes,
    GraphometricCanvas? Canvas,
    GraphometricDevice? Device,
    string? Image,
    bool? ConsentTerms,
    bool? ConsentLegal,
    IReadOnlyDictionary<string, string?>? Identity,
    string? Ip,
    string? UserAgent) : ICommand<SignatureSignResultDto>;
