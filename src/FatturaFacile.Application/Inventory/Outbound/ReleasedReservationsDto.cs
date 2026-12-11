// <copyright file="ReleasedReservationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// The result of releasing the reservations of a sales order.
/// </summary>
/// <param name="Released">The number of reservations that were released.</param>
public sealed record ReleasedReservationsDto(int Released);
