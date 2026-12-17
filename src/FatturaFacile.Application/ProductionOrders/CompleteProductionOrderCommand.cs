// <copyright file="CompleteProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Completes an order technically.</summary>
/// <param name="Id">The order.</param>
public sealed record CompleteProductionOrderCommand(Guid Id) : ICommand<ProductionOrderDto>, ITransactionalRequest;
