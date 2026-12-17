// <copyright file="ResolveNonConformanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Closes a non-conformance.</summary>
public sealed record ResolveNonConformanceCommand : ICommand<ProductionNonConformanceDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformance.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the disposition.</summary>
    public Optional<string?> Disposition { get; init; }

    /// <summary>Gets the corrective action.</summary>
    public Optional<string?> CorrectiveAction { get; init; }
}
