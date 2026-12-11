// <copyright file="ReturnsSummaryReasonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// The returns of a reason in the period.
/// </summary>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="RmaCount">The returns with that reason.</param>
/// <param name="Quantity">The quantity returned.</param>
public sealed record ReturnsSummaryReasonDto(string ReasonCode, int RmaCount, decimal Quantity);
