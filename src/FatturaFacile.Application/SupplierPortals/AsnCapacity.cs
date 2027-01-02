// <copyright file="AsnCapacity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// How much of an order line can still be announced.
/// </summary>
/// <param name="Reserved">The quantity already on the way on other notices.</param>
/// <param name="Shippable">The open quantity not yet on a notice.</param>
/// <param name="MaxShippable">The shippable quantity extended by the over-receipt tolerance.</param>
public sealed record AsnCapacity(
    decimal Reserved,
    decimal Shippable,
    decimal MaxShippable);
