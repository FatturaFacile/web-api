// <copyright file="RiskFactorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// One factor of the credit risk score.
/// </summary>
/// <param name="Key">The factor.</param>
/// <param name="Value">The measured value.</param>
/// <param name="Points">The points the factor adds.</param>
public sealed record RiskFactorDto(
    string Key,
    string? Value,
    decimal Points);
