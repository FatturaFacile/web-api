// <copyright file="PreviewNotificationTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Renders a template with sample values.</summary>
/// <param name="Variables">Values that replace the samples.</param>
public sealed record PreviewNotificationTemplateCommand(IReadOnlyDictionary<string, string>? Variables) : IRequest<NotificationEmail>
{
    /// <summary>Gets the template, taken from the route.</summary>
    public Guid Id { get; init; }
}
