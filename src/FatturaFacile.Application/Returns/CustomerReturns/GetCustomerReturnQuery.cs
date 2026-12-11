// <copyright file="GetCustomerReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Gets a customer return with its lines ("GET /api/v1/returns/customer-returns/{id}").
/// </summary>
/// <param name="Id">The customer return.</param>
public sealed record GetCustomerReturnQuery(Guid Id) : IQuery<CustomerReturnDto>;
