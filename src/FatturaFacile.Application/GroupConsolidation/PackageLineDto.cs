// <copyright file="PackageLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A row of a reporting package.</summary>
public sealed record PackageLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the source account.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the group account.</summary>
    public string GroupAccountCode { get; init; } = string.Empty;

    /// <summary>Gets the nature.</summary>
    public string Nature { get; init; } = string.Empty;

    /// <summary>Gets the debit.</summary>
    public string Debit { get; init; } = string.Empty;

    /// <summary>Gets the credit.</summary>
    public string Credit { get; init; } = string.Empty;

    /// <summary>Gets the balance.</summary>
    public string Balance { get; init; } = string.Empty;

    /// <summary>Gets the opening balance.</summary>
    public string? OpeningBalance { get; init; }

    /// <summary>Gets the counterparty.</summary>
    public Guid? CounterpartyNodeId { get; init; }

    /// <summary>Gets the intercompany tag.</summary>
    public string? IcTag { get; init; }
}
