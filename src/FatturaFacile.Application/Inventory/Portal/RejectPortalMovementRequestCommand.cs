// <copyright file="RejectPortalMovementRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Rejects a movement request of a customer (the legacy "PortalMovementRequestController::reject").
/// </summary>
/// <param name="Id">The request.</param>
public sealed record RejectPortalMovementRequestCommand(Guid Id) : ICommand<PortalMovementRequestDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the note of the decision.
    /// </summary>
    public Optional<string?> DecisionNote { get; init; }
}
