// <copyright file="CancelChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Cancels an order.</summary>
/// <param name="Id">The order.</param>
public sealed record CancelChangeOrderCommand(Guid Id) : ICommand<ChangeOrderDto>, ITransactionalRequest;
