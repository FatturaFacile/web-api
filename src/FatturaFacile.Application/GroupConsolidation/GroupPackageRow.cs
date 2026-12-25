// <copyright file="GroupPackageRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A row of a reporting package as read from a file or from the books, before the mapping.</summary>
public sealed record GroupPackageRow
{
    /// <summary>Gets the row number.</summary>
    public int Row { get; init; }

    /// <summary>Gets the source account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the declared group account.</summary>
    public string? GroupAccountCode { get; init; }

    /// <summary>Gets the declared nature.</summary>
    public string? Nature { get; init; }

    /// <summary>Gets the debit.</summary>
    public decimal Debit { get; init; }

    /// <summary>Gets the credit.</summary>
    public decimal Credit { get; init; }

    /// <summary>Gets the opening balance.</summary>
    public decimal? OpeningBalance { get; init; }

    /// <summary>Gets the counterparty entity, by identifier or code.</summary>
    public string? Counterparty { get; init; }

    /// <summary>Gets the intercompany tag.</summary>
    public string? IcTag { get; init; }
}
