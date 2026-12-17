// <copyright file="UpdateNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Changes the details and the cost of poor quality of an NCR.</summary>
public sealed record UpdateNcrCommand : NcrCostFields, ICommand<NcrDto>, ITransactionalRequest
{
    /// <summary>Gets the NCR.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the severity.</summary>
    public Optional<string?> Severity { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }
}
