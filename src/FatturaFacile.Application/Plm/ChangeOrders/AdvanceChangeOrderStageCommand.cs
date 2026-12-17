// <copyright file="AdvanceChangeOrderStageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Moves an order along the workflow.</summary>
public sealed record AdvanceChangeOrderStageCommand : ICommand<ChangeOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the requested stage.</summary>
    public Optional<string?> WorkflowStage { get; init; }
}
