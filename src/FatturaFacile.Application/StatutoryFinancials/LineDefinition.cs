// <copyright file="LineDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A line of a statutory statement (reference data).</summary>
/// <param name="Code">The code.</param>
/// <param name="Family">IT, CH or ALL.</param>
/// <param name="Statement">The statement.</param>
/// <param name="Variant">The income statement or cash flow method, or "any".</param>
/// <param name="ParentCode">The parent line.</param>
/// <param name="Sign">1 adds to the parent, -1 subtracts.</param>
/// <param name="Side">asset, liability_equity, revenue, cost, subtotal or flow.</param>
/// <param name="SortOrder">The position.</param>
/// <param name="Schemes">The schemes that show the line.</param>
/// <param name="Formula">Pairs of line code and sign for a computed line.</param>
/// <param name="CfGroup">The cash flow group.</param>
/// <param name="XbrlElement">The taxonomy element.</param>
/// <param name="IsRounding">Whether the line only holds rounding differences.</param>
public sealed record LineDefinition(
    string Code,
    string Family,
    string Statement,
    string Variant,
    string? ParentCode,
    int Sign,
    string Side,
    int SortOrder,
    IReadOnlyList<string> Schemes,
    IReadOnlyList<IReadOnlyList<System.Text.Json.JsonElement>>? Formula,
    string? CfGroup,
    string? XbrlElement,
    bool IsRounding);
