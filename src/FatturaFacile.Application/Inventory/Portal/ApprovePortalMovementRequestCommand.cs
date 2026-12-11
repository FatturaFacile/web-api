// <copyright file="ApprovePortalMovementRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Approves a movement request of a customer (the legacy "PortalMovementRequestController::approve").
/// </summary>
/// <param name="Id">The request.</param>
public sealed record ApprovePortalMovementRequestCommand(Guid Id) : ICommand<PortalMovementRequestDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the note of the decision.
    /// </summary>
    public Optional<string?> DecisionNote { get; init; }
}
