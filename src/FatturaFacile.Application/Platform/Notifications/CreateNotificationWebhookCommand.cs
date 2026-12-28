// <copyright file="CreateNotificationWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Registers a webhook for the notifications of the caller.</summary>
/// <param name="Name">The name.</param>
/// <param name="Url">The https address.</param>
/// <param name="Secret">The signing secret; one is generated when absent.</param>
/// <param name="EventKeys">The subscribed events; every event when empty.</param>
/// <param name="TimeoutSeconds">The longest wait.</param>
/// <param name="IsActive">Whether events are posted.</param>
[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "The text of the user is validated.")]
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The text of the user is validated.")]
public sealed record CreateNotificationWebhookCommand(
    string? Name,
    string? Url,
    string? Secret,
    IReadOnlyList<string>? EventKeys,
    int? TimeoutSeconds,
    bool? IsActive) : IRequest<NotificationWebhookDto>;
