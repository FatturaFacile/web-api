// <copyright file="WmsCountSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>
/// The counted and uncounted lines of a count session with the variance against the system quantity.
/// </summary>
/// <param name="SessionId">The session.</param>
/// <param name="SessionNumber">The document number.</param>
/// <param name="Status">The status.</param>
/// <param name="Blind">Whether the session is blind.</param>
/// <param name="LinesTotal">The number of lines.</param>
/// <param name="LinesCounted">The number of counted lines.</param>
/// <param name="LinesWithVariance">The number of counted lines that differ from the system.</param>
/// <param name="VarianceValue">The value of the differences; hidden in a blind session until a supervisor reveals it.</param>
/// <param name="RecountRequired">The number of lines to count again.</param>
/// <param name="Lines">The lines; the system quantity is left out of a blind session until it is revealed.</param>
public sealed record WmsCountSummaryDto(
    Guid SessionId,
    string SessionNumber,
    string Status,
    bool Blind,
    int LinesTotal,
    int LinesCounted,
    int LinesWithVariance,
    decimal? VarianceValue,
    int RecountRequired,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Lines);
