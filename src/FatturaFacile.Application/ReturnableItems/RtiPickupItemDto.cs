// <copyright file="RtiPickupItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>One line of a pickup request.</summary>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="ContainerTypeCode">The container type code.</param>
/// <param name="ContainerTypeName">The container type name.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="Serials">The serials.</param>
public sealed record RtiPickupItemDto(Guid ContainerTypeId, string ContainerTypeCode, string ContainerTypeName, decimal Quantity, IReadOnlyList<string> Serials);
