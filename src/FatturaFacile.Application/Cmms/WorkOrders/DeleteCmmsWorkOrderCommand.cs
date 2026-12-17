// <copyright file="DeleteCmmsWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Deletes a draft work order.</summary>
/// <param name="Id">The work order.</param>
public sealed record DeleteCmmsWorkOrderCommand(Guid Id) : ICommand<MediatR.Unit>, ITransactionalRequest;
