// <copyright file="PickLotRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// The lot of a pick line.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="ExpirationDate">The expiration date, if any.</param>
public sealed record PickLotRefDto(Guid Id, string LotNumber, DateOnly? ExpirationDate);
