// <copyright file="MatrixCellInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A cell sent by the grid.</summary>
public sealed record MatrixCellInput
{
    /// <summary>Gets the date of the cell.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the hours.</summary>
    public Optional<decimal?> Hours { get; init; }

    /// <summary>Gets what was done.</summary>
    public Optional<string?> Description { get; init; }
}
