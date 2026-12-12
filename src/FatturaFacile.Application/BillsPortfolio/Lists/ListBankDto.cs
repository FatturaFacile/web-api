// <copyright file="ListBankDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The bank account of a presentation list.</summary>
public sealed record ListBankDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name of the bank.</summary>
    public string BankName { get; init; } = string.Empty;

    /// <summary>Gets the IBAN.</summary>
    public string Iban { get; init; } = string.Empty;
}
