// <copyright file="ListBezugsteuerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Lists the reverse-charge entries ("GET /api/v1/swiss-vat/bezugsteuer").
/// </summary>
/// <param name="Status">Only the entries of this status.</param>
/// <param name="PeriodFrom">Only the entries of an invoice dated on or after this day.</param>
/// <param name="PeriodTo">Only the entries of an invoice dated on or before this day.</param>
public sealed record ListBezugsteuerQuery(string? Status = null, DateOnly? PeriodFrom = null, DateOnly? PeriodTo = null)
    : IQuery<IReadOnlyList<SwissVatBezugsteuerDto>>;
