// <copyright file="DossierRunSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A run documented by the dossier.</summary>
/// <param name="RunCode">The code.</param>
/// <param name="RunType">The type.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
public sealed record DossierRunSummary(string RunCode, string RunType, DateOnly PeriodStart, DateOnly PeriodEnd);
