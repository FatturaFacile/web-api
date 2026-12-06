// <copyright file="SalesOrderContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The customer summary shown on a sales order.
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The company name, else the full name of the person.</param>
public sealed record SalesOrderContactDto(Guid Id, string Name);
