// <copyright file="IntercompanyManualLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A line of a manual consolidation adjustment.
/// </summary>
public sealed record IntercompanyManualLineDto
{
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
}
