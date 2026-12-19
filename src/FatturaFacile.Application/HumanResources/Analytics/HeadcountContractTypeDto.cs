// <copyright file="HeadcountContractTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The people on a type of contract.</summary>
public sealed record HeadcountContractTypeDto
{
    /// <summary>Gets the type of contract; unknown without an active contract.</summary>
    public string ContractType { get; init; } = string.Empty;

    /// <summary>Gets the number of people.</summary>
    public int Headcount { get; init; }
}
