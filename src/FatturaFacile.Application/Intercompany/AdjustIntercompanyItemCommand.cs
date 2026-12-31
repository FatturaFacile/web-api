// <copyright file="AdjustIntercompanyItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Adjusts an item.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record AdjustIntercompanyItemCommand(Guid Id) : IRequest<IntercompanyReconciliationItemDto>
{
    /// <summary>Gets why.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the amount of the adjustment.</summary>
    public decimal? AdjustmentAmount { get; init; }
}
