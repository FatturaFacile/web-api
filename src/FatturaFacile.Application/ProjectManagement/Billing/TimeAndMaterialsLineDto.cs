// <copyright file="TimeAndMaterialsLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>One line of a time and materials draft.</summary>
public sealed record TimeAndMaterialsLineDto
{
    /// <summary>Gets the kind: hours or cost.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public string? Uom { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets the amount before the cap.</summary>
    public decimal Gross { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal Cost { get; init; }

    /// <summary>Gets the amount billed after the cap.</summary>
    public decimal Amount { get; init; }
}
