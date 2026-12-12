// <copyright file="UpdateItemProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Saves the logistic profile of a stock item ("PUT /api/v1/wms/packing/item-profiles/{id}"): the profile is replaced as a whole.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
public sealed record UpdateItemProfileCommand(Guid StockItemId) : ICommand<ItemProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the packed length in centimetres.</summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>Gets the packed width in centimetres.</summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>Gets the packed height in centimetres.</summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>Gets whether the item can be stacked; true when not sent.</summary>
    public Optional<bool?> IsStackable { get; init; }
}
