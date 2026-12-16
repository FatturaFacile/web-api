// <copyright file="UpdateDunningStrategyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>Changes a dunning strategy; only the fields that are sent change, and steps that are sent replace all the steps.</summary>
public sealed record UpdateDunningStrategyCommand : ICommand<DunningStrategyDto>, ITransactionalRequest, IDunningStrategyBody
{
    /// <summary>Gets the strategy.</summary>
    public Guid Id { get; init; }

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
