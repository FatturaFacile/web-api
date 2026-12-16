// <copyright file="UpdateRollupVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Recalculates a simulated version.</summary>
public sealed record UpdateRollupVersionCommand : RollupVersionFields, ICommand<RollupVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid Id { get; init; }
}
