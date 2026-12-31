// <copyright file="AdrMixedLoadingRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>A mixed loading rule.</summary>
public sealed record AdrMixedLoadingRuleDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ClassA value.</summary>
    public string ClassA { get; init; } = string.Empty;

    /// <summary>Gets the ClassB value.</summary>
    public string ClassB { get; init; } = string.Empty;

    /// <summary>Gets the Rule value.</summary>
    public string Rule { get; init; } = string.Empty;

    /// <summary>Gets the ReasonCode value.</summary>
    public string ReasonCode { get; init; } = string.Empty;

    /// <summary>Gets the Source value.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the IsGlobal value.</summary>
    public bool IsGlobal { get; init; }
}
