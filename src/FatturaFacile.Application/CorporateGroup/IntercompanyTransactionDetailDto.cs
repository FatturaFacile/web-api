// <copyright file="IntercompanyTransactionDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>An intercompany operation with its companies and the documents the user may see.</summary>
public sealed record IntercompanyTransactionDetailDto : IntercompanyTransactionDto
{
    /// <summary>Gets the selling company.</summary>
    public IntercompanyCompanyDto? Seller { get; init; }

    /// <summary>Gets the buying company.</summary>
    public IntercompanyCompanyDto? Buyer { get; init; }

    /// <summary>Gets the documents.</summary>
    public IReadOnlyList<IntercompanyDocumentDto> Documents { get; init; } = [];
}
