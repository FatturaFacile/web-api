// <copyright file="CreateRollupVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Creates a simulated version and runs the rollup.</summary>
public sealed record CreateRollupVersionCommand : RollupVersionFields, ICommand<RollupVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the currency, the accounting currency when missing.</summary>
    public Optional<string?> CurrencyCode { get; init; }
}
