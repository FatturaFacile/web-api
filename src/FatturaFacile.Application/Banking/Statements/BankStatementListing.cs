// <copyright file="BankStatementListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Listing rules of the bank statements: the grid columns.
/// </summary>
public static class BankStatementListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<BankStatement> Columns { get; } = new GridColumnMap<BankStatement>()
        .Add("id", s => s.Id)
        .Add("source_format", s => s.SourceFormat)
        .Add("account_iban", s => s.AccountIban)
        .Add("statement_date", s => s.StatementDate)
        .Add("currency", s => s.Currency)
        .Add("total_entries", s => s.TotalEntries)
        .Add("status", s => s.Status)
        .Add("created_at", s => s.CreatedAt);
}
