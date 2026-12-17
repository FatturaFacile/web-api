// <copyright file="CreateQmcNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Raises a non-conformity with its details.</summary>
public sealed record CreateQmcNcrCommand : NcrFields, ICommand<QmcNcrDto>, ITransactionalRequest
{
    /// <summary>Gets the source.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the detection date.</summary>
    public Optional<DateOnly?> DetectedAt { get; init; }
}
