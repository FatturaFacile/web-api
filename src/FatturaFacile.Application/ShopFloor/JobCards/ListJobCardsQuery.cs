// <copyright file="ListJobCardsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Lists job cards, latest first.</summary>
public sealed record ListJobCardsQuery : IQuery<GridResult<JobCardDto>>
{
    /// <summary>Gets the grid request.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the production order filter.</summary>
    public string? ProductionOrderId { get; init; }
}
