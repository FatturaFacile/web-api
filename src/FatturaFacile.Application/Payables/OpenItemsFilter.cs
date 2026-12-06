// <copyright file="OpenItemsFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The raw query string of the open items list (Laravel "OpenItemIndexRequest"); the validator accepts it before the handler
/// reads it.
/// </summary>
/// <param name="SupplierId">Restricts the list to a supplier.</param>
/// <param name="Status">The status ("open", "in_proposal", "authorized", "paid", "disputed" or "blocked").</param>
/// <param name="Kind">The kind ("invoice" or "credit_note").</param>
/// <param name="Currency">The currency (three characters).</param>
/// <param name="DueFrom">The first due date.</param>
/// <param name="DueTo">The last due date.</param>
/// <param name="AsOf">The day the cash discount is worked out at.</param>
/// <param name="Search">Searches the document number (at most 100 characters).</param>
/// <param name="OnlyPayable">Keeps only the open items with a balance (a boolean).</param>
/// <param name="SkontoEligible">Keeps only the items that can still earn the cash discount (a boolean).</param>
/// <param name="PerPage">The page size, validated here (1 to 200).</param>
/// <param name="Page">The page, validated here (1 or more).</param>
public sealed record OpenItemsFilter(
    string? SupplierId,
    string? Status,
    string? Kind,
    string? Currency,
    string? DueFrom,
    string? DueTo,
    string? AsOf,
    string? Search,
    string? OnlyPayable,
    string? SkontoEligible,
    string? PerPage,
    string? Page);
