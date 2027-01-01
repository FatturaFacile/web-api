// <copyright file="GenerateCrmForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Computes and saves the forecast of a period.</summary>
public sealed record GenerateCrmForecastCommand : ICommand<CrmForecastDto>, ITransactionalRequest
{
    /// <summary>Gets the period: "YYYY-MM" selects a month, any other label the whole pipeline.</summary>
    public string? Period { get; init; }

    /// <summary>Gets the representative, empty for the team.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the quota.</summary>
    public decimal? QuotaAmount { get; init; }
}
