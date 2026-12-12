// <copyright file="PickShelfLifeContextDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The sale a pick is for.
/// </summary>
/// <param name="SalesOrderId">The sales order, if the pick list was made for one.</param>
/// <param name="CustomerId">The customer of the order, if any.</param>
/// <param name="SalesChannel">The sales channel the caller named, if any.</param>
/// <param name="ReferenceDate">The day the residual shelf life is measured at.</param>
public sealed record PickShelfLifeContextDto(Guid? SalesOrderId, Guid? CustomerId, string? SalesChannel, DateOnly ReferenceDate);
