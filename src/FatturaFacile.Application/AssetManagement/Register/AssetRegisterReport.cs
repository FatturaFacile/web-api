// <copyright file="AssetRegisterReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The answer of the register: a page of rows with the totals, or a file.</summary>
public sealed record AssetRegisterReport
{
    /// <summary>Gets the file of a csv or pdf request.</summary>
    public LedgerExportFile? File { get; init; }

    /// <summary>Gets the rows of the page.</summary>
    public IReadOnlyList<AssetRegisterRowDto> Rows { get; init; } = [];

    /// <summary>Gets the page number.</summary>
    public int CurrentPage { get; init; }

    /// <summary>Gets the number of pages.</summary>
    public int LastPage { get; init; }

    /// <summary>Gets the number of rows of all pages.</summary>
    public int Total { get; init; }

    /// <summary>Gets the heading.</summary>
    public AssetRegisterHeaderDto Header { get; init; } = new();

    /// <summary>Gets the sums per category.</summary>
    public IReadOnlyList<AssetRegisterSubtotalDto> CategorySubtotals { get; init; } = [];

    /// <summary>Gets the grand totals.</summary>
    public AssetRegisterTotalsDto Totals { get; init; } = new();
}
