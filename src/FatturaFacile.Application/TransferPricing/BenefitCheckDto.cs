// <copyright file="BenefitCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A point of the benefit test checklist.</summary>
/// <param name="Key">The point.</param>
/// <param name="Checked">Whether the evidence shows it.</param>
/// <param name="EvidenceNote">The note on the evidence.</param>
public sealed record BenefitCheckDto(string Key, bool Checked, string? EvidenceNote);
