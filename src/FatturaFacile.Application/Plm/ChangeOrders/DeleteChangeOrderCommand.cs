// <copyright file="DeleteChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Deletes a draft change order.</summary>
/// <param name="Id">The order.</param>
public sealed record DeleteChangeOrderCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
