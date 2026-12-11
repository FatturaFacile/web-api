// <copyright file="LineBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// Where the stock of a received line was put.
/// </summary>
/// <param name="Destination">The location of the free stock, or <see langword="null"/> when none was needed.</param>
/// <param name="Quarantine">The quarantine location, or <see langword="null"/> when the goods are not in quarantine.</param>
public sealed record LineBooking(Guid? Destination, Guid? Quarantine);
