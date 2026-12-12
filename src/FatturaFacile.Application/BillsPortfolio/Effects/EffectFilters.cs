// <copyright file="EffectFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The filters of the effect list.</summary>
/// <param name="Status">Statuses, comma separated.</param>
/// <param name="EffectType">The kind of instrument.</param>
/// <param name="Direction">The direction.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="StampStatus">The stamp compliance.</param>
/// <param name="DueFrom">The first due date (yyyy-MM-dd).</param>
/// <param name="DueTo">The last due date (yyyy-MM-dd).</param>
/// <param name="Search">Text in the number, protocol or drawee.</param>
public sealed record EffectFilters(
    string? Status,
    string? EffectType,
    string? Direction,
    string? CustomerId,
    string? SupplierId,
    string? BankAccountId,
    string? StampStatus,
    string? DueFrom,
    string? DueTo,
    string? Search);
