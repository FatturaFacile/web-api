// <copyright file="QuoteCarrierRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Prices a parcel with a carrier: the services it offers with price, currency and transit time. Only the drivers whose carrier has
/// a rating API answer; the others are refused with a 422.
/// </summary>
/// <param name="Id">The carrier.</param>
public sealed record QuoteCarrierRatesCommand(Guid Id) : ICommand<IReadOnlyList<CarrierRateDto>>
{
    /// <summary>
    /// Gets the packing list the parcel is made of (not used until the packing lists are ported).
    /// </summary>
    public Optional<Guid?> StockPackingListId { get; init; }

    /// <summary>
    /// Gets the number of packages (1 to 99, default 1).
    /// </summary>
    public Optional<int?> PackagesCount { get; init; }

    /// <summary>
    /// Gets the gross weight in kilograms (0 or more).
    /// </summary>
    public Optional<decimal?> GrossWeightKg { get; init; }

    /// <summary>
    /// Gets the address of the recipient (required).
    /// </summary>
    public Optional<CarrierRecipient?> Recipient { get; init; }
}
