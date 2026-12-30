// <copyright file="NotificationDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>An entry of the delivery register.</summary>
/// <param name="Id">The delivery.</param>
/// <param name="EventKey">The event.</param>
/// <param name="Category">The category.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Title">The title.</param>
/// <param name="Url">The frontend route.</param>
/// <param name="Status">The state.</param>
/// <param name="AttemptCount">The attempts.</param>
/// <param name="Error">The last error.</param>
/// <param name="DueAt">When a held delivery may leave.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="SentAt">When it was sent.</param>
/// <param name="OpenedAt">When it was opened.</param>
/// <param name="FailedAt">When it failed.</param>
public sealed record NotificationDeliveryDto(
    Guid Id,
    string EventKey,
    string Category,
    string Channel,
    string Title,
    string? Url,
    string Status,
    int AttemptCount,
    string? Error,
    DateTime? DueAt,
    DateTime? CreatedAt,
    DateTime? SentAt,
    DateTime? OpenedAt,
    DateTime? FailedAt);
