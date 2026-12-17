// <copyright file="DeleteRoutingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Deletes a routing with its operations.</summary>
/// <param name="Id">The routing.</param>
public sealed record DeleteRoutingCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
