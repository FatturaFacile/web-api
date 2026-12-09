// <copyright file="CreatePpeBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Registers identical items with the serial codes PREFIX-000001, PREFIX-000002 and so on.
/// </summary>
public sealed record CreatePpeBatchCommand : PpeFields, ICommand<IReadOnlyList<PpeDto>>, ITransactionalRequest
{
    /// <summary>Gets the prefix of the serial codes.</summary>
    public Optional<string?> Prefix { get; init; }

    /// <summary>Gets how many items to register.</summary>
    public Optional<int?> Count { get; init; }
}
