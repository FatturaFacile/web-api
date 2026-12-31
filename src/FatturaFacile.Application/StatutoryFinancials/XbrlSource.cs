// <copyright file="XbrlSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>What an XBRL instance is written from.</summary>
public sealed record XbrlSource
{
    /// <summary>Gets the taxonomy.</summary>
    public required XbrlTaxonomy Taxonomy { get; init; }

    /// <summary>Gets the decimals of the amounts.</summary>
    public required int Scale { get; init; }

    /// <summary>Gets the identifier of the entity.</summary>
    public required string Identifier { get; init; }

    /// <summary>Gets the reporting year.</summary>
    public required FiscalYear Year { get; init; }

    /// <summary>Gets the comparative year.</summary>
    public FiscalYear? PriorYear { get; init; }

    /// <summary>Gets the balance sheet lines.</summary>
    public required IReadOnlyList<StatutoryLineDto> BalanceSheet { get; init; }

    /// <summary>Gets the income statement lines.</summary>
    public required IReadOnlyList<StatutoryLineDto> IncomeStatement { get; init; }

    /// <summary>Gets the cash flow lines.</summary>
    public IReadOnlyList<StatutoryLineDto> CashFlow { get; init; } = [];

    /// <summary>Gets the tables of the notes.</summary>
    public JsonObject? Notes { get; init; }
}
