// <copyright file="ConvertRpAllocationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Turns a tentative booking into a committed one once the opportunity is won and the project exists.</summary>
public sealed record ConvertRpAllocationCommand : ICommand<RpAllocationOutcomeDto>, ITransactionalRequest
{
    /// <summary>Gets the allocation.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project the booking now belongs to; the project of the booking when absent.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the work breakdown node.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }
}
