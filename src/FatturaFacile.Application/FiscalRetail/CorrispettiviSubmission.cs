// <copyright file="CorrispettiviSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>What a transmission channel answered.</summary>
/// <param name="Status">The state on the channel.</param>
/// <param name="Reference">The reference given by the channel.</param>
public sealed record CorrispettiviSubmission(string Status, string Reference);
