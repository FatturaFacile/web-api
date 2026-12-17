// <copyright file="UpdateRoutingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings;

/// <summary>Changes a routing and, when sent, its whole operation list.</summary>
public sealed record UpdateRoutingCommand : RoutingFields, ICommand<RoutingDto>, ITransactionalRequest
{
    /// <summary>Gets the routing.</summary>
    public Guid Id { get; init; }
}
