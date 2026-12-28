// <copyright file="BenefitCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>A point of the benefit test checklist.</summary>
/// <param name="Key">The point.</param>
/// <param name="Checked">Whether the evidence shows it.</param>
/// <param name="EvidenceNote">The note on the evidence.</param>
public sealed record BenefitCheck(string Key, bool Checked, string? EvidenceNote);
