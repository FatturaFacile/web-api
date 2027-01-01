// <copyright file="RtiPickupItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>What to collect of one container type.</summary>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Serials">The serials.</param>
public sealed record RtiPickupItemInput(Guid? ContainerTypeId = null, decimal? Quantity = null, IReadOnlyList<string>? Serials = null);
