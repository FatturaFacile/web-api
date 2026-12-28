// <copyright file="ReserveRetailStockCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Holds stock for the lines of an order, all or nothing.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Reference">The order reference.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="TtlMinutes">How long the hold lasts; 30 by default, 0 until committed or released.</param>
/// <param name="Lines">The lines.</param>
public sealed record ReserveRetailStockCommand(
    string? Channel,
    string? Reference,
    Guid? WarehouseId,
    int? TtlMinutes,
    IReadOnlyList<RetailReservationLineInput>? Lines) : IRequest<IReadOnlyList<RetailStockReservationDto>>;
