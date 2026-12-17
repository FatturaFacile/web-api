// <copyright file="AssignCmmsWorkOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Assigns and schedules a work order.</summary>
public sealed record AssignCmmsWorkOrderCommand : ICommand<CmmsWorkOrderSheetDto>, ITransactionalRequest
{
    /// <summary>Gets the work order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user.</summary>
    public Optional<Guid?> AssignedToUserId { get; init; }

    /// <summary>Gets the technician.</summary>
    public Optional<Guid?> TechnicianId { get; init; }

    /// <summary>Gets when the work is planned.</summary>
    public Optional<DateTime?> ScheduledFor { get; init; }
}
