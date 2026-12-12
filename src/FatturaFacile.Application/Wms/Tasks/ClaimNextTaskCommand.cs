// <copyright file="ClaimNextTaskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Gives the calling operator the most urgent task and starts it ("POST /api/v1/wms/tasks/claim-next"); null when the queue holds
/// nothing for the operator.
/// </summary>
public sealed record ClaimNextTaskCommand : ICommand<TaskDto?>, ITransactionalRequest
{
    /// <summary>Gets the warehouse the operator works in, any when none.</summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
