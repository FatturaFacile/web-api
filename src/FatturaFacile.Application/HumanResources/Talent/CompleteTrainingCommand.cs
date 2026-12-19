// <copyright file="CompleteTrainingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Completes a training record with its final score and issues the certificate.</summary>
public sealed record CompleteTrainingCommand : ICommand<TrainingRecordDto>, ITransactionalRequest
{
    /// <summary>Gets the training record.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the final score, 0 to 100 (100 when left out).</summary>
    public Optional<decimal?> Score { get; init; }
}
