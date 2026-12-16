// <copyright file="CreateExclusionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Excludes a customer, or one of its open items, from dunning.</summary>
public sealed record CreateExclusionCommand : ICommand<ExclusionDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the open item; every item of the customer when omitted.</summary>
    public Optional<Guid?> ReceivableItemId { get; init; }

    /// <summary>Gets the type: manual, dispute or legal_hold.</summary>
    public Optional<string?> Type { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
