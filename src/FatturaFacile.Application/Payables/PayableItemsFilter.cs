// <copyright file="PayableItemsFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The raw query string of the items list (Laravel "PayablesItemsIndexRequest"), in the names of the web client; the validator
/// accepts it before the handler reads it.
/// </summary>
/// <param name="SupplierId">Restricts the list to a supplier.</param>
/// <param name="Status">The client status ("open", "in_batch", "authorized", "paid", "disputed" or "blocked").</param>
/// <param name="DocumentType">The client document type ("xml_invoice", "qr_bill", "manual_bill" or "credit_note").</param>
/// <param name="Currency">The currency (three characters).</param>
/// <param name="DueFrom">The first due date.</param>
/// <param name="DueTo">The last due date.</param>
/// <param name="SkontoOnly">Keeps only the items that can still earn the cash discount (a boolean).</param>
/// <param name="OpenOnly">Keeps only the items with an open balance (a boolean).</param>
/// <param name="Search">Searches the document number (at most 100 characters).</param>
/// <param name="PerPage">The page size, validated here (1 to 200).</param>
/// <param name="Page">The page, validated here (1 or more).</param>
public sealed record PayableItemsFilter(
    string? SupplierId,
    string? Status,
    string? DocumentType,
    string? Currency,
    string? DueFrom,
    string? DueTo,
    string? SkontoOnly,
    string? OpenOnly,
    string? Search,
    string? PerPage,
    string? Page);
