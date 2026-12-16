// <copyright file="TreeRootDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The holding and its master account at the root of the tree of a pool.</summary>
public sealed record TreeRootDto
{
    /// <summary>Gets the holding company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the legal name of the holding.</summary>
    public string? CompanyName { get; init; }

    /// <summary>Gets the country of the holding.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the master account.</summary>
    public Guid BankAccountId { get; init; }

    /// <summary>Gets the IBAN of the master account.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the name of the bank.</summary>
    public string? BankName { get; init; }

    /// <summary>Gets the balance of the master account.</summary>
    public decimal Balance { get; init; }

    /// <summary>Gets the participants.</summary>
    public IReadOnlyList<TreeNodeDto> Children { get; init; } = [];
}
