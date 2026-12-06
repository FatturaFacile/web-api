// <copyright file="LetteringResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// The outcome of the lettering of some lines (Laravel "JournalLetteringService::letter").
/// </summary>
/// <param name="LetteringCode">The code that was assigned.</param>
/// <param name="LetteredOn">The date of the lettering.</param>
/// <param name="Lines">The number of lines lettered.</param>
public sealed record LetteringResultDto(string LetteringCode, string LetteredOn, int Lines);
