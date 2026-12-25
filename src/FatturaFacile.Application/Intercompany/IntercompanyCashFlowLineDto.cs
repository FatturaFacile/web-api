// <copyright file="IntercompanyCashFlowLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A line of the consolidated cash flow statement.
/// </summary>
public sealed record IntercompanyCashFlowLineDto
{
    /// <summary>Gets the line.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the section: operating, investing, financing or fx.</summary>
    public string Section { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the label.</summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = string.Empty;
}
