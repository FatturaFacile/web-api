// <copyright file="SaveCrmStageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Creates or updates a pipeline stage.</summary>
public sealed record SaveCrmStageCommand : ICommand<CrmStageDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the pipeline id.</summary>
    public Optional<Guid?> PipelineId { get; init; }

    /// <summary>Gets the forecast category.</summary>
    public Optional<string?> ForecastCategory { get; init; }

    /// <summary>Gets the translations.</summary>
    public Optional<Dictionary<string, string?>?> Translations { get; init; }

    /// <summary>Gets the sequence.</summary>
    public Optional<int?> Sequence { get; init; }

    /// <summary>Gets the default probability.</summary>
    public Optional<decimal?> DefaultProbability { get; init; }

    /// <summary>Gets the is won.</summary>
    public Optional<bool?> IsWon { get; init; }

    /// <summary>Gets the is lost.</summary>
    public Optional<bool?> IsLost { get; init; }

    /// <summary>Gets the stale days.</summary>
    public Optional<int?> StaleDays { get; init; }

    /// <summary>Gets the is active.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the reprice open opportunities.</summary>
    public Optional<bool?> RepriceOpenOpportunities { get; init; }
}
