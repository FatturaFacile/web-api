// <copyright file="ConvertPlannedOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProductionOrders;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Converts a make planned order into a production order.</summary>
/// <param name="Id">The planned order.</param>
public sealed record ConvertPlannedOrderCommand(Guid Id) : ICommand<ProductionOrderDto>, ITransactionalRequest;
