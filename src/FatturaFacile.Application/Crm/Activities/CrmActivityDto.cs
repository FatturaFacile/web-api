// <copyright file="CrmActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>A CRM activity.</summary>
public sealed class CrmActivityDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the type.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the priority.</summary>
    public string Priority { get; set; } = string.Empty;

    /// <summary>Gets or sets the due date.</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Gets or sets the completed at.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the reminder at.</summary>
    public DateTime? ReminderAt { get; set; }

    /// <summary>Gets or sets the reminder sent at.</summary>
    public DateTime? ReminderSentAt { get; set; }

    /// <summary>Gets or sets the assigned user id.</summary>
    public Guid? AssignedUserId { get; set; }

    /// <summary>Gets or sets the created by user id.</summary>
    public Guid? CreatedByUserId { get; set; }

    /// <summary>Gets or sets the related type.</summary>
    public string? RelatedType { get; set; }

    /// <summary>Gets or sets the related id.</summary>
    public Guid? RelatedId { get; set; }

    /// <summary>Gets or sets the duration minutes.</summary>
    public int? DurationMinutes { get; set; }

    /// <summary>Gets or sets the location.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string? Outcome { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the created at.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the updated at.</summary>
    public DateTime? UpdatedAt { get; set; }
}
