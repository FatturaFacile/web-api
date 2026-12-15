// <copyright file="ListSmartLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Lists the lines of the reconciliation workbench.</summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListSmartLinesQuery(GridRequest Grid) : IQuery<GridResult<SmartLineDto>>
{
    /// <summary>Gets the state: "open" (default), "reconciled" or "all".</summary>
    public string? Status { get; init; }

    /// <summary>Gets the direction.</summary>
    public string? Direction { get; init; }

    /// <summary>Gets the statement.</summary>
    public Guid? StatementId { get; init; }

    /// <summary>Gets the text searched in description, counterpart and references.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the minimum confidence of a pending proposal.</summary>
    public int? MinConfidence { get; init; }

    /// <summary>Gets a value indicating whether only lines with a pending proposal are listed.</summary>
    public bool WithProposals { get; init; }
}
