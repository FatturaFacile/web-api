// <copyright file="SignatureSignResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The outcome of a signature.</summary>
/// <param name="Status">The outcome: signed or pending.</param>
/// <param name="EnvelopeStatus">The status of the envelope afterwards.</param>
/// <param name="Features">The measures of the pen strokes of a graphometric capture; the strokes themselves are never returned.</param>
public sealed record SignatureSignResultDto(string Status, string EnvelopeStatus, GraphometricFeaturesDto? Features = null);
