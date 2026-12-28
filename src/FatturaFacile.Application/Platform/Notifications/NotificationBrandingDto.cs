// <copyright file="NotificationBrandingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The branding of the notification e-mails.</summary>
/// <param name="LogoUrl">The logo.</param>
/// <param name="PrimaryColor">The accent colour.</param>
/// <param name="SecondaryColor">The header colour.</param>
/// <param name="FooterText">The footer.</param>
/// <param name="SenderName">The sender name.</param>
/// <param name="SenderEmail">The sender address.</param>
public sealed record NotificationBrandingDto(string? LogoUrl, string PrimaryColor, string SecondaryColor, string? FooterText, string? SenderName, string? SenderEmail);
