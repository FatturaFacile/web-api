// <copyright file="LimitProposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>The credit limit the latest score of a customer supports.</summary>
public sealed record LimitProposalDto
{
    /// <summary>Gets the score the proposal comes from.</summary>
    public Guid ScoreId { get; init; }

    /// <summary>Gets the rating.</summary>
    public string Rating { get; init; } = string.Empty;

    /// <summary>Gets the score.</summary>
    public decimal Score { get; init; }

    /// <summary>Gets the risk level.</summary>
    public string RiskLevel { get; init; } = string.Empty;

    /// <summary>Gets a quarter of the turnover of the last twelve months.</summary>
    public decimal QuarterlyTurnover { get; init; }

    /// <summary>Gets the proposed limit.</summary>
    public decimal ProposedLimit { get; init; }

    /// <summary>Gets the limit now in force; zero means no limit.</summary>
    public decimal CurrentLimit { get; init; }
}
