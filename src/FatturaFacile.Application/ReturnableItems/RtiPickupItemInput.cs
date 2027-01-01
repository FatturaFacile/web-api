// <copyright file="RtiPickupItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>What to collect of one container type.</summary>
public sealed record RtiPickupItemInput(Guid? ContainerTypeId = null, decimal? Quantity = null, IReadOnlyList<string>? Serials = null);
