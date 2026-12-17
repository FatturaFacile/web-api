// <copyright file="MrpProposalFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.MrpPlanning.Proposals;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.MrpPlanning;

/// <summary>The query string filters of the proposal list.</summary>
public sealed record MrpProposalFilters
{
    /// <summary>Gets the run id filter.</summary>
    [FromQuery(Name = "run_id")]
    public string? RunId { get; init; }

    /// <summary>Gets the proposal type filter.</summary>
    [FromQuery(Name = "proposal_type")]
    public string? ProposalType { get; init; }

    /// <summary>Gets the status filter.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; init; }

    /// <summary>Gets the exception code filter.</summary>
    [FromQuery(Name = "exception_code")]
    public string? ExceptionCode { get; init; }

    /// <summary>Gets the item id filter.</summary>
    [FromQuery(Name = "item_id")]
    public string? ItemId { get; init; }

    /// <summary>Gets the work center id filter.</summary>
    [FromQuery(Name = "work_center_id")]
    public string? WorkCenterId { get; init; }

    /// <summary>Gets the need by from filter.</summary>
    [FromQuery(Name = "need_by_from")]
    public string? NeedByFrom { get; init; }

    /// <summary>Gets the need by to filter.</summary>
    [FromQuery(Name = "need_by_to")]
    public string? NeedByTo { get; init; }

    /// <summary>The query of the filters.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="grid">The grid request.</param>
    /// <returns>The query.</returns>
    public static ListMrpProposalsQuery ToQuery(MrpProposalFilters filters, GridRequest grid)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return new ListMrpProposalsQuery
        {
            Grid = grid,
            RunId = filters.RunId,
            ProposalType = filters.ProposalType,
            Status = filters.Status,
            ExceptionCode = filters.ExceptionCode,
            ItemId = filters.ItemId,
            WorkCenterId = filters.WorkCenterId,
            NeedByFrom = filters.NeedByFrom,
            NeedByTo = filters.NeedByTo,
        };
    }
}
