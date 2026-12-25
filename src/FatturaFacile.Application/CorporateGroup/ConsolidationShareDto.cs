// <copyright file="ConsolidationShareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>What one company contributes to an account.</summary>
public sealed record ConsolidationShareDto
{
    /// <summary>Gets the debit.</summary>
    public decimal Debit { get; init; }

    /// <summary>Gets the credit.</summary>
    public decimal Credit { get; init; }
}
