// <copyright file="SlotEstimate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The breakdown of a slot length.</summary>
/// <param name="DurationMinutes">The duration minutes.</param>
/// <param name="BaseMinutes">The base minutes.</param>
/// <param name="PalletMinutes">The pallet minutes.</param>
/// <param name="ParcelMinutes">The parcel minutes.</param>
/// <param name="CapacityFloorMinutes">The capacity floor minutes.</param>
/// <param name="RoundedToGrid">The rounded to grid.</param>
/// <param name="GridMinutes">The grid minutes.</param>
public sealed record SlotEstimate(int DurationMinutes, decimal BaseMinutes, decimal PalletMinutes, decimal ParcelMinutes, int CapacityFloorMinutes, bool RoundedToGrid, int GridMinutes);
