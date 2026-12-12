// <copyright file="CarrierTrackingEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// A status of a parcel told by a carrier.
/// </summary>
/// <param name="Status">The status.</param>
/// <param name="OccurredAt">When it happened (UTC).</param>
/// <param name="Description">The description, if any.</param>
/// <param name="Location">The location, if any.</param>
public sealed record CarrierTrackingEvent(string Status, DateTime OccurredAt, string? Description, string? Location);
