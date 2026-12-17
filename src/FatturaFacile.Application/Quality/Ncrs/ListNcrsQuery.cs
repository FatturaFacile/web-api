// <copyright file="ListNcrsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>The NCRs of the company.</summary>
public sealed record ListNcrsQuery : IRequest<GridResult<NcrDto>>
{
    /// <summary>Gets the grid request.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the status: open, dispositioned, closed or cancelled.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the severity.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the source type.</summary>
    public string? SourceType { get; init; }

    /// <summary>Gets the disposition.</summary>
    public string? Disposition { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the text searched in number and title.</summary>
    public string? Search { get; init; }
}
