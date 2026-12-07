// <copyright file="SaveEnasarcoParameterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Saves the ENASARCO parameters of a year and an agent type, replacing the figures that were saved (Laravel
/// "EnasarcoController@saveParameter").
/// </summary>
public sealed record SaveEnasarcoParameterCommand : ICommand<EnasarcoParameterDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the year.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the agent type.
    /// </summary>
    public string? AgentType { get; init; }

    /// <summary>
    /// Gets the contribution rate in percent.
    /// </summary>
    public decimal? RatePercent { get; init; }

    /// <summary>
    /// Gets the share of the contribution the agent bears, in percent.
    /// </summary>
    public decimal? AgentSharePercent { get; init; }

    /// <summary>
    /// Gets the annual ceiling of the commissions.
    /// </summary>
    public decimal? AnnualCeiling { get; init; }

    /// <summary>
    /// Gets the minimum annual contribution; zero when it is not sent.
    /// </summary>
    public decimal? MinimumContribution { get; init; }

    /// <summary>
    /// Gets where the figures come from.
    /// </summary>
    public string? Source { get; init; }
}
