// <copyright file="UpdateCrmActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Reschedules, reassigns or cancels an open activity.</summary>
public sealed record UpdateCrmActivityCommand : ICommand<CrmActivityDto>, ITransactionalRequest
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the subject.</summary>
    public Optional<string?> Subject { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the due date.</summary>
    public Optional<DateTime?> DueDate { get; init; }

    /// <summary>Gets the reminder at.</summary>
    public Optional<DateTime?> ReminderAt { get; init; }

    /// <summary>Gets the assigned user id.</summary>
    public Optional<Guid?> AssignedUserId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the location.</summary>
    public Optional<string?> Location { get; init; }

    /// <summary>Gets the duration minutes.</summary>
    public Optional<int?> DurationMinutes { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }
}
