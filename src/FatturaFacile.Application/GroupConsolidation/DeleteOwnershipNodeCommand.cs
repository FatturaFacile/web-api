// <copyright file="DeleteOwnershipNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Removes an entity without subsidiaries.</summary>
/// <param name="NodeId">The node.</param>
public sealed record DeleteOwnershipNodeCommand(Guid NodeId)
    : ICommand<bool>, ITransactionalRequest;
