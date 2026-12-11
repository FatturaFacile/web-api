// <copyright file="InspectRmaLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// The inspection of a received line of a return authorisation.
/// </summary>
public sealed record InspectRmaLineInput
{
    /// <summary>Gets the line of the return.</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the quantity inspected (default the quantity received).</summary>
    public Optional<decimal?> QuantityInspected { get; init; }

    /// <summary>Gets what is done with the goods.</summary>
    public Optional<string?> Disposition { get; init; }

    /// <summary>Gets the warehouse the goods are put in.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the supplier the goods go back to.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the notes of the inspection.</summary>
    public Optional<string?> Notes { get; init; }
}
