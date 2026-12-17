// <copyright file="ListSubcontractOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>The subcontract orders.</summary>
public sealed record ListSubcontractOrdersQuery : IQuery<GridResult<SubcontractOrderDto>>
{
    /// <summary>Gets the grid.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the production order filter.</summary>
    public string? ProductionOrderId { get; init; }
}
