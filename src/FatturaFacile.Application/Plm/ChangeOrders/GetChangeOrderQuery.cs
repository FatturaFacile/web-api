// <copyright file="GetChangeOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Reads a change order.</summary>
/// <param name="Id">The order.</param>
public sealed record GetChangeOrderQuery(Guid Id) : IQuery<ChangeOrderDto>;
