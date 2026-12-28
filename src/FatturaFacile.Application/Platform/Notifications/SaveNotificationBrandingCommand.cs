// <copyright file="SaveNotificationBrandingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Sets the branding of the company.</summary>
/// <param name="LogoUrl">The logo.</param>
/// <param name="PrimaryColor">The accent colour.</param>
/// <param name="SecondaryColor">The header colour.</param>
/// <param name="FooterText">The footer.</param>
/// <param name="SenderName">The sender name.</param>
/// <param name="SenderEmail">The sender address.</param>
public sealed record SaveNotificationBrandingCommand(string? LogoUrl, string? PrimaryColor, string? SecondaryColor, string? FooterText, string? SenderName, string? SenderEmail) : IRequest<NotificationBrandingDto>;
