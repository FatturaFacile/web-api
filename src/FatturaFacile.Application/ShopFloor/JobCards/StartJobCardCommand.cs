// <copyright file="StartJobCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Starts a job card on an operation.</summary>
public sealed record StartJobCardCommand : ICommand<JobCardDto>, ITransactionalRequest
{
    /// <summary>Gets the operation.</summary>
    public Optional<Guid?> ProductionOrderOperationId { get; init; }

    /// <summary>Gets the operator.</summary>
    public Optional<Guid?> OperatorId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Optional<Guid?> MachineId { get; init; }
}
