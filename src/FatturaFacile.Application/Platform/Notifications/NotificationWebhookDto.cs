// <copyright file="NotificationWebhookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>A notification webhook.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Url">The address.</param>
/// <param name="EventKeys">The subscribed events.</param>
/// <param name="TimeoutSeconds">The longest wait.</param>
/// <param name="IsActive">Whether events are posted.</param>
/// <param name="LastStatusCode">The status code of the last post.</param>
/// <param name="LastResponseBody">The start of the last answer.</param>
/// <param name="LastTriggeredAt">When the last post was made.</param>
/// <param name="CreatedAt">The creation instant.</param>
public sealed record NotificationWebhookDto(
    Guid Id,
    string Name,
    string Url,
    IReadOnlyList<string> EventKeys,
    int TimeoutSeconds,
    bool IsActive,
    int? LastStatusCode,
    string? LastResponseBody,
    DateTime? LastTriggeredAt,
    DateTime? CreatedAt)
{
    /// <summary>Gets the signing secret; present only in the answer to the creation.</summary>
    public string? Secret { get; init; }
}
