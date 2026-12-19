// <copyright file="ExpenseCardAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A corporate card as returned to clients.</summary>
public sealed record ExpenseCardAccountDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name of the card holder.</summary>
    public string HolderName { get; init; } = string.Empty;

    /// <summary>Gets the last four digits.</summary>
    public string CardLast4 { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the issuer.</summary>
    public string? Issuer { get; init; }
}
