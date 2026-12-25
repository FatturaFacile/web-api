// <copyright file="EligibilityCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The threshold check of a dossier with its explanation.</summary>
public sealed record EligibilityCheckDto : EligibilityDto
{
    /// <summary>Gets the translated explanation.</summary>
    public WordingDto Message { get; init; } = new(string.Empty, string.Empty);

    /// <summary>Gets a value indicating whether the cash flow statement is mandatory.</summary>
    public bool CashFlowRequired { get; init; }
}
