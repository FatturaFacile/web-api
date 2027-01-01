// <copyright file="GetCrmSalesBoardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Reads the sales board, creating the default pipeline first.</summary>
public sealed record GetCrmSalesBoardCommand : ICommand<CrmBoardDto>, ITransactionalRequest
{
    /// <summary>Gets the pipeline id.</summary>
    public Guid? PipelineId { get; init; }

    /// <summary>Gets the owner user id.</summary>
    public Guid? OwnerUserId { get; init; }

    /// <summary>Gets the from.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the to.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets the forecast category.</summary>
    public string? ForecastCategory { get; init; }

    /// <summary>Gets the search.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the per column.</summary>
    public int? PerColumn { get; init; }
}
