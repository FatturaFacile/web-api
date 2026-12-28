// <copyright file="PosTerminalSettingsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The settings document sent with a terminal; also the shape it is stored in.</summary>
/// <param name="Shortcuts">The keyboard shortcuts by action.</param>
/// <param name="ReceiptLayout">The receipt layout document.</param>
/// <param name="Rounding">The rounding rule.</param>
/// <param name="LoyaltyPointValue">The value of one loyalty point.</param>
/// <param name="CashDenominations">The notes and coins counted at closing.</param>
public sealed record PosTerminalSettingsInput(
    IReadOnlyDictionary<string, string>? Shortcuts = null,
    JsonElement? ReceiptLayout = null,
    PosRoundingInput? Rounding = null,
    decimal? LoyaltyPointValue = null,
    IReadOnlyList<decimal>? CashDenominations = null);
