// <copyright file="DecideChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Approves or rejects a change order.</summary>
public sealed record DecideChangeOrderCommand : ICommand<ChangeOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the change order.</summary>
    public Guid ChangeOrderId { get; init; }

    /// <summary>Gets a value indicating whether it is approved.</summary>
    public bool Approve { get; init; }

    /// <summary>Gets the reason of a rejection.</summary>
    public Optional<string?> Reason { get; init; }
}
