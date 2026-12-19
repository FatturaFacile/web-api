// <copyright file="FrontierTaxTreatment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>How the Swiss withholding tax of a frontier worker is treated.</summary>
/// <param name="Regime">The regime in force.</param>
/// <param name="SharePercent">The Swiss share of the ordinary tax of the new regime, in percent.</param>
/// <param name="ShareAlreadyApplied">Whether the share was already applied to the tax basis of the payslips.</param>
public sealed record FrontierTaxTreatment(string Regime, decimal SharePercent, bool ShareAlreadyApplied);
