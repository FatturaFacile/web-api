// <copyright file="LeadTimeSampleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The lead time sample dto.</summary>
/// <param name="PoId">The po id.</param>
/// <param name="PoNumber">The po number.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="OrderedOn">The ordered on.</param>
/// <param name="ReceivedOn">The received on.</param>
/// <param name="Days">The days.</param>
public sealed record LeadTimeSampleDto(Guid PoId, string PoNumber, string? SupplierName, DateOnly OrderedOn, DateOnly ReceivedOn, int Days);
