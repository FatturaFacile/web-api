// <copyright file="IntercompanyEliminationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A line of the elimination journal, with the account balance before and after it.
/// </summary>
public sealed record IntercompanyEliminationLineDto
{
    /// <summary>Gets the number of the line.</summary>
    public int LineNumber { get; init; }

    /// <summary>Gets the entity, if any.</summary>
    public Guid? EntityTenantId { get; init; }

    /// <summary>Gets the account code.</summary>
    public string AccountCode { get; init; } = string.Empty;

    /// <summary>Gets the account name.</summary>
    public string AccountName { get; init; } = string.Empty;

    /// <summary>Gets the account type.</summary>
    public string AccountType { get; init; } = string.Empty;

    /// <summary>Gets the debit.</summary>
    public string Debit { get; init; } = string.Empty;

    /// <summary>Gets the credit.</summary>
    public string Credit { get; init; } = string.Empty;

    /// <summary>Gets the balance of the account before the line.</summary>
    public string PreEliminationAmount { get; init; } = string.Empty;

    /// <summary>Gets the balance of the account after the line.</summary>
    public string PostEliminationAmount { get; init; } = string.Empty;
}
