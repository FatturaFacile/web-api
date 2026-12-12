// <copyright file="IPickingCartBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// The fields shared by the create and the update of a picking cart.
/// </summary>
public interface IPickingCartBody
{
    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the barcode, unique in the company; the code when empty.</summary>
    public Optional<string?> Barcode { get; }

    /// <summary>Gets the number of compartments (1 to 60).</summary>
    public Optional<int?> SlotCount { get; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; }
}
