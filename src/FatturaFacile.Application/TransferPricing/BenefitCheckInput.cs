// <copyright file="BenefitCheckInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A checklist point as sent.</summary>
/// <param name="Key">The point.</param>
/// <param name="Checked">Whether it is ticked.</param>
/// <param name="EvidenceNote">The note on the evidence.</param>
public sealed record BenefitCheckInput(string? Key, bool? Checked, string? EvidenceNote);
