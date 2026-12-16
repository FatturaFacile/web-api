// <copyright file="GetCustomerHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.History;

/// <summary>Reads the dunning and recovery history of a customer.</summary>
/// <param name="CustomerId">The customer.</param>
public sealed record GetCustomerHistoryQuery(Guid CustomerId) : IQuery<CustomerHistoryDto>;
