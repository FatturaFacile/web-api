// <copyright file="ChangeCrmOpportunityStageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Moves a deal to the stage with a code.</summary>
public sealed record ChangeCrmOpportunityStageCommand : ICommand<CrmOpportunityDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the target stage code.</summary>
    public string? TargetStageCode { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the probability.</summary>
    public decimal? Probability { get; init; }

    /// <summary>Gets the forecast category.</summary>
    public string? ForecastCategory { get; init; }

    /// <summary>Gets the win loss reason.</summary>
    public string? WinLossReason { get; init; }

    /// <summary>Gets the loss reason code.</summary>
    public string? LossReasonCode { get; init; }

    /// <summary>Gets the loss notes.</summary>
    public string? LossNotes { get; init; }

    /// <summary>Gets the competitor.</summary>
    public string? Competitor { get; init; }

    /// <summary>Gets the actual close date.</summary>
    public DateOnly? ActualCloseDate { get; init; }
}
