// <copyright file="SettleOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Settles and closes a completed order.</summary>
public sealed record SettleOrderCommand : SettlementFields, ICommand<SettlementPlan>, ITransactionalRequest;
