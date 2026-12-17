// <copyright file="CreateChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Creates a draft change order.</summary>
public sealed record CreateChangeOrderCommand : ChangeOrderFields, ICommand<ChangeOrderDto>, ITransactionalRequest;
