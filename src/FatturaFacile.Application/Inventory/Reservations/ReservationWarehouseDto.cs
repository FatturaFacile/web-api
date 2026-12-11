// <copyright file="ReservationWarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// The summary of the warehouse of a reservation.
/// </summary>
/// <param name="Id">The warehouse.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="WarehouseType">The type of the warehouse.</param>
public sealed record ReservationWarehouseDto(Guid Id, string Code, string Name, string WarehouseType);
