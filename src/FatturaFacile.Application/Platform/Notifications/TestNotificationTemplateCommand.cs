// <copyright file="TestNotificationTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Sends a template with sample values to one address.</summary>
/// <param name="Email">The recipient; the address of the caller when empty.</param>
public sealed record TestNotificationTemplateCommand(string? Email) : IRequest<NotificationTestSendDto>
{
    /// <summary>Gets the template, taken from the route.</summary>
    public Guid Id { get; init; }
}
