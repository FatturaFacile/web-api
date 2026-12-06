// <copyright file="PayablesAgingFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The raw query string of the payables aging, its exports and the items summary (Laravel "PayablesAgingRequest"); the
/// validators accept it before the handlers read it.
/// </summary>
/// <param name="AsOf">The report date.</param>
/// <param name="SupplierId">Restricts the report to a supplier.</param>
/// <param name="Currency">The currency (three characters).</param>
/// <param name="Detail">Whether to include detail (a boolean; accepted and ignored by the client contract).</param>
/// <param name="Locale">The language of the labels ("it", "de", "fr" or "en").</param>
public sealed record PayablesAgingFilter(string? AsOf, string? SupplierId, string? Currency, string? Detail, string? Locale);
