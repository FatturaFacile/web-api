// <copyright file="RunConsolidationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Consolidates the books of companies of the group over a period and stores the run.</summary>
public sealed record RunConsolidationCommand : ICommand<ConsolidationReportDto>, ITransactionalRequest
{
    /// <summary>Gets the name; built from the period when not sent.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? PeriodEnd { get; init; }

    /// <summary>Gets the companies; every company when none is sent.</summary>
    public IReadOnlyList<Guid>? CompanyIds { get; init; }

    /// <summary>Gets the currency of the figures, that of the first company by default.</summary>
    public string? GroupCurrency { get; init; }

    /// <summary>Gets the rates into the group currency, by currency.</summary>
    public IReadOnlyDictionary<string, decimal>? ExchangeRates { get; init; }
}
