// <copyright file="ListInspectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Lists the inspections, open ones first.</summary>
public sealed record ListInspectionsQuery : IRequest<GridResult<InspectionDto>>
{
    /// <summary>Gets the grid request.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the trigger stage.</summary>
    public string? Stage { get; init; }

    /// <summary>Gets the result.</summary>
    public string? Result { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the source kind.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the source.</summary>
    public Guid? SourceId { get; init; }

    /// <summary>Gets the control plan.</summary>
    public Guid? ControlPlanId { get; init; }
}
