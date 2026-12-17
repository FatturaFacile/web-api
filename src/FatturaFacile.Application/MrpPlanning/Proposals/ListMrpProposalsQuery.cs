// <copyright file="ListMrpProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Proposals;

/// <summary>Lists the proposals of a run.</summary>
public sealed record ListMrpProposalsQuery : IQuery<GridResult<MrpProposalDto>>
{
    /// <summary>Gets the grid request.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the run; the latest completed one by default.</summary>
    public string? RunId { get; init; }

    /// <summary>Gets the proposal type.</summary>
    public string? ProposalType { get; init; }

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the exception code.</summary>
    public string? ExceptionCode { get; init; }

    /// <summary>Gets the item.</summary>
    public string? ItemId { get; init; }

    /// <summary>Gets the work center.</summary>
    public string? WorkCenterId { get; init; }

    /// <summary>Gets the first need date.</summary>
    public string? NeedByFrom { get; init; }

    /// <summary>Gets the last need date.</summary>
    public string? NeedByTo { get; init; }
}
