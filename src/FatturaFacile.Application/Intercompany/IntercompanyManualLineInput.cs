// <copyright file="IntercompanyManualLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A line of a manual adjustment as it was asked for.
/// </summary>
public sealed record IntercompanyManualLineInput
{
    /// <summary>Gets the entity, if any.</summary>
    public Guid? EntityTenantId { get; init; }

    /// <summary>Gets the account code.</summary>
    public string? AccountCode { get; init; }

    /// <summary>Gets the account name.</summary>
    public string? AccountName { get; init; }

    /// <summary>Gets the account type.</summary>
    public string? AccountType { get; init; }

    /// <summary>Gets the debit.</summary>
    public decimal? Debit { get; init; }

    /// <summary>Gets the credit.</summary>
    public decimal? Credit { get; init; }
}
