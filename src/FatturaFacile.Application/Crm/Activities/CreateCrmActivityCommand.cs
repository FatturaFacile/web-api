// <copyright file="CreateCrmActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Logs an activity.</summary>
public sealed record CreateCrmActivityCommand : ICommand<CrmActivityDto>, ITransactionalRequest
{
    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the priority.</summary>
    public string? Priority { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateTime? DueDate { get; init; }

    /// <summary>Gets the reminder at.</summary>
    public DateTime? ReminderAt { get; init; }

    /// <summary>Gets the assigned user id.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the related type.</summary>
    public string? RelatedType { get; init; }

    /// <summary>Gets the related id.</summary>
    public Guid? RelatedId { get; init; }

    /// <summary>Gets the duration minutes.</summary>
    public int? DurationMinutes { get; init; }

    /// <summary>Gets the location.</summary>
    public string? Location { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
