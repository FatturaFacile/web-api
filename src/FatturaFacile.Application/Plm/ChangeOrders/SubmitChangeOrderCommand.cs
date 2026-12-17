// <copyright file="SubmitChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Sends a draft for approval.</summary>
/// <param name="Id">The order.</param>
public sealed record SubmitChangeOrderCommand(Guid Id) : ICommand<ChangeOrderDto>, ITransactionalRequest;
