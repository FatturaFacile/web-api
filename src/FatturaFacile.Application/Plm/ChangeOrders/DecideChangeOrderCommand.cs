// <copyright file="DecideChangeOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>The decision of the approver whose turn it is.</summary>
public sealed record DecideChangeOrderCommand : ICommand<ChangeOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decision: approve or reject.</summary>
    public Optional<string?> Decision { get; init; }

    /// <summary>Gets the comment, required to reject.</summary>
    public Optional<string?> Comment { get; init; }
}
