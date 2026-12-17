// <copyright file="StartProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Starts a released order.</summary>
/// <param name="Id">The order.</param>
public sealed record StartProductionOrderCommand(Guid Id) : ICommand<ProductionOrderDto>, ITransactionalRequest;
