// <copyright file="F24PrefillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The lines proposed for a month.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="Lines">The lines.</param>
/// <param name="Total">The debits.</param>
public sealed record F24PrefillDto(
    int Year,
    int Month,
    DateOnly DueDate,
    IReadOnlyList<F24DraftLineDto> Lines,
    decimal Total);
