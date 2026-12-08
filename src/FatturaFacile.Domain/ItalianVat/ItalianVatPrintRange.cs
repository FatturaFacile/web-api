// <copyright file="ItalianVatPrintRange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// What a definitive print covers: the period, the protocols and the pages.
/// </summary>
/// <param name="Year">The register year.</param>
/// <param name="PeriodFrom">The date of the first printed line.</param>
/// <param name="PeriodTo">The date the print closes.</param>
/// <param name="FirstProtocol">The first printed protocol.</param>
/// <param name="LastProtocol">The last printed protocol.</param>
/// <param name="EntriesCount">The number of printed lines.</param>
/// <param name="PageFrom">The first page.</param>
/// <param name="PageTo">The last page.</param>
public sealed record ItalianVatPrintRange(int Year, DateOnly PeriodFrom, DateOnly PeriodTo, int FirstProtocol, int LastProtocol, int EntriesCount, int PageFrom, int PageTo);
