// <copyright file="GetSalesReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Gets a sales return with its customer and its lines ("GET /api/v1/sales/returns/{id}").
/// </summary>
/// <param name="Id">The return identifier.</param>
public sealed record GetSalesReturnQuery(Guid Id) : IQuery<SalesReturnDto>;
