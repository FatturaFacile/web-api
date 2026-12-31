// <copyright file="AdrViolationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>Two lines that may not, or only conditionally, be loaded together.</summary>
/// <param name="LineA">The first line key.</param>
/// <param name="LineB">The second line key.</param>
/// <param name="ClassA">The class of the first line.</param>
/// <param name="ClassB">The class of the second line.</param>
/// <param name="Rule">The rule.</param>
/// <param name="ReasonCode">The reason code.</param>
/// <param name="Source">The source of the rule.</param>
public sealed record AdrViolationDto(string LineA, string LineB, string ClassA, string ClassB, string Rule, string ReasonCode, string Source)
{
    /// <summary>Gets the translated reason.</summary>
    public string Reason { get; init; } = string.Empty;
}
