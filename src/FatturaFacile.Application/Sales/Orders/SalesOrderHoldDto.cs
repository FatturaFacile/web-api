// <copyright file="SalesOrderHoldDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// An active hold on a sales order (for example a credit hold).
/// </summary>
/// <param name="Id">The hold identifier.</param>
/// <param name="Status">The hold status.</param>
/// <param name="Reason">The reason of the hold.</param>
/// <param name="CreatedAt">The time the hold was placed.</param>
public sealed record SalesOrderHoldDto(string Id, string Status, string Reason, DateTime? CreatedAt);
