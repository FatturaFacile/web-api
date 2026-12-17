// <copyright file="RaiseNonConformanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Raises a non-conformance outside an inspection.</summary>
public sealed record RaiseNonConformanceCommand : ICommand<ProductionNonConformanceDto>, ITransactionalRequest
{
    /// <summary>Gets the production order.</summary>
    public Optional<Guid?> ProductionOrderId { get; init; }

    /// <summary>Gets the item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the severity.</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the kind of defect.</summary>
    public Optional<string?> DefectType { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
