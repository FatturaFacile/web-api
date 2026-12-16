// <copyright file="IDunningStrategyBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Dunning;

/// <summary>The fields of a dunning strategy.</summary>
public interface IDunningStrategyBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; }

    /// <summary>Gets a value indicating whether the strategy is the default one.</summary>
    public Optional<bool?> IsDefault { get; }

    /// <summary>Gets a value indicating whether the strategy can be given to new cases.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the ordered steps.</summary>
    public Optional<IReadOnlyList<DunningStepInput>?> Steps { get; }
}
