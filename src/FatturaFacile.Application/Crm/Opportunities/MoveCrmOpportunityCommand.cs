// <copyright file="MoveCrmOpportunityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Moves a deal on the board.</summary>
public sealed record MoveCrmOpportunityCommand : ICommand<CrmMoveResultDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the stage id.</summary>
    public Guid? StageId { get; init; }

    /// <summary>Gets the position.</summary>
    public int? Position { get; init; }

    /// <summary>Gets the probability.</summary>
    public decimal? Probability { get; init; }

    /// <summary>Gets the forecast category.</summary>
    public string? ForecastCategory { get; init; }

    /// <summary>Gets the loss reason code.</summary>
    public string? LossReasonCode { get; init; }

    /// <summary>Gets the competitor.</summary>
    public string? Competitor { get; init; }

    /// <summary>Gets the loss notes.</summary>
    public string? LossNotes { get; init; }
}
