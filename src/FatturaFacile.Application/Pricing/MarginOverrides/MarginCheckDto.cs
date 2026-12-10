// <copyright file="MarginCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// The margin of a stored sales document, for the guardrail badge before confirming it.
/// </summary>
/// <param name="Status">The worst verdict of the lines.</param>
/// <param name="MarginPercent">The lowest margin among the lines with that verdict.</param>
/// <param name="ThresholdPercent">The minimum margin of that line's policy.</param>
/// <param name="Lines">The verdict of every line with a known product.</param>
/// <param name="HasApproval">Whether an override approval exists for the document.</param>
public sealed record MarginCheckDto(
    string Status,
    string? MarginPercent,
    string? ThresholdPercent,
    IReadOnlyList<MarginLineDto> Lines,
    bool HasApproval);
