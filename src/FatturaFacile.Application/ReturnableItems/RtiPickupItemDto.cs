// <copyright file="RtiPickupItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One line of a pickup request.</summary>
public sealed record RtiPickupItemDto(Guid ContainerTypeId, string ContainerTypeCode, string ContainerTypeName, decimal Quantity, IReadOnlyList<string> Serials);
