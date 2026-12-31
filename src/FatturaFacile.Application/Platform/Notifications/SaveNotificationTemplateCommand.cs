// <copyright file="SaveNotificationTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Changes a template; changing a default creates or changes the copy of the company.</summary>
/// <param name="Subject">The subject.</param>
/// <param name="BodyHtml">The HTML body.</param>
/// <param name="BodyText">The text body.</param>
/// <param name="IsActive">Whether it is used.</param>
public sealed record SaveNotificationTemplateCommand(string? Subject, string? BodyHtml, string? BodyText, bool? IsActive) : IRequest<NotificationTemplateDto>
{
    /// <summary>Gets the template, taken from the route.</summary>
    public Guid Id { get; init; }
}
