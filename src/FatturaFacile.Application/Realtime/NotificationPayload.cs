// <copyright file="NotificationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// A notification as shown by the notification centre.
/// </summary>
/// <param name="Id">The notification identifier.</param>
/// <param name="Type">The notification type.</param>
/// <param name="Data">The free-form data (title, message, url, ...); keys are sent as-is.</param>
/// <param name="ReadAt">When the notification was read, if it was.</param>
/// <param name="CreatedAt">When the notification was created.</param>
public sealed record NotificationPayload(
    string Id,
    string Type,
    IReadOnlyDictionary<string, object?> Data,
    DateTimeOffset? ReadAt,
    DateTimeOffset CreatedAt);
