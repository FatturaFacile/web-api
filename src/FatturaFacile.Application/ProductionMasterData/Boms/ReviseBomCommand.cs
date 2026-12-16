// <copyright file="ReviseBomCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Copies a revision into a new draft.</summary>
public sealed record ReviseBomCommand : ICommand<BomDto>, ITransactionalRequest
{
    /// <summary>Gets the source revision.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new label.</summary>
    public Optional<string?> NewRevision { get; init; }

    /// <summary>Gets why the bill changes.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the start of validity.</summary>
    public Optional<DateOnly?> EffectiveFrom { get; init; }

    /// <summary>Gets the line changes.</summary>
    public Optional<IReadOnlyList<BomComponentInput>?> Components { get; init; }
}
