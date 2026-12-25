// <copyright file="DossierWithholdingRisk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The Swiss withholding tax at risk if the charge were requalified as a hidden profit distribution.</summary>
/// <param name="Rate">The rate in percent.</param>
/// <param name="AtRiskAmount">The amount at risk.</param>
/// <param name="ExposureAmount">The tax on it.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Reasons">Why it is at risk.</param>
public sealed record DossierWithholdingRisk(int Rate, string AtRiskAmount, string ExposureAmount, string Currency, IReadOnlyList<string> Reasons);
