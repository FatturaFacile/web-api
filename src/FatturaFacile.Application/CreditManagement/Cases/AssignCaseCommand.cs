// <copyright file="AssignCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Sets the collector of an open case; null clears it.</summary>
public sealed record AssignCaseCommand : ICommand<CollectionCaseDto>, ITransactionalRequest
{
    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the collector; the field must be sent, and null clears the collector.</summary>
    public Optional<Guid?> CollectorId { get; init; }
}
