// <copyright file="UpdateNotificationWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Changes the given values of a webhook.</summary>
/// <param name="Id">The webhook.</param>
/// <param name="Name">The name.</param>
/// <param name="Url">The https address.</param>
/// <param name="EventKeys">The subscribed events.</param>
/// <param name="TimeoutSeconds">The longest wait.</param>
/// <param name="IsActive">Whether events are posted.</param>
[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "The text of the user is validated.")]
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The text of the user is validated.")]
public sealed record UpdateNotificationWebhookCommand(
    Guid Id,
    string? Name,
    string? Url,
    IReadOnlyList<string>? EventKeys,
    int? TimeoutSeconds,
    bool? IsActive) : IRequest<NotificationWebhookDto>;
