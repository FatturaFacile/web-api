// <copyright file="CreateDunningStrategyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Creates a dunning strategy with its ordered steps; the first strategy of a company is its default.</summary>
public sealed record CreateDunningStrategyCommand : ICommand<DunningStrategyDto>, ITransactionalRequest, IDunningStrategyBody
{
    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Description { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsDefault { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<IReadOnlyList<DunningStepInput>?> Steps { get; init; }
}
