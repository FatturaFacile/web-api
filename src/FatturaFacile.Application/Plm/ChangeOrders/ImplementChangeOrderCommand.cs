// <copyright file="ImplementChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Implements an approved order.</summary>
/// <param name="Id">The order.</param>
public sealed record ImplementChangeOrderCommand(Guid Id) : ICommand<ChangeOrderDto>, ITransactionalRequest;
