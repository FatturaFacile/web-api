// <copyright file="ContainQmcNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Records what is done with the affected goods of a non-conformity.</summary>
public sealed record ContainQmcNcrCommand : ICommand<QmcNcrDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the disposition.</summary>
    public Optional<string?> Disposition { get; init; }

    /// <summary>Gets the action taken.</summary>
    public Optional<string?> Action { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public Optional<decimal?> QuantityAffected { get; init; }

    /// <summary>Gets the defective quantity.</summary>
    public Optional<decimal?> QuantityDefective { get; init; }

    /// <summary>Gets the estimated cost.</summary>
    public Optional<decimal?> EstimatedCost { get; init; }
}
