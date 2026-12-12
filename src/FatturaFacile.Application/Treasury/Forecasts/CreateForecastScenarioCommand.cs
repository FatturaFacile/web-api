// <copyright file="CreateForecastScenarioCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Creates a forecast scenario: it is active and is not the baseline.
/// </summary>
public sealed record CreateForecastScenarioCommand : ICommand<ForecastScenarioDto>, ITransactionalRequest
{
    /// <summary>Gets the code: capital letters, digits and underscores, unique in the tenant.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description, if any.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the days the collections are delayed by, 0 when left out.</summary>
    public Optional<int?> CollectionDelayDays { get; init; }

    /// <summary>Gets the days the payments are brought forward by, 0 when left out.</summary>
    public Optional<int?> DisbursementAccelerationDays { get; init; }

    /// <summary>Gets the factor the expected inflows are multiplied by, 1 when left out.</summary>
    public Optional<decimal?> SalesGrowthFactor { get; init; }
}
