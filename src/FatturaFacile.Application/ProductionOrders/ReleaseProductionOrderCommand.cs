// <copyright file="ReleaseProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Releases a planned order.</summary>
/// <param name="Id">The order.</param>
public sealed record ReleaseProductionOrderCommand(Guid Id) : ICommand<ProductionOrderDto>, ITransactionalRequest;
