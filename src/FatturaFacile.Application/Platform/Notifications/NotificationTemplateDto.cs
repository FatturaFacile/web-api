// <copyright file="NotificationTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>An e-mail template.</summary>
/// <param name="Id">The template.</param>
/// <param name="TenantId">The company, empty for a default.</param>
/// <param name="EventKey">The event.</param>
/// <param name="Locale">The language.</param>
/// <param name="Subject">The subject.</param>
/// <param name="BodyHtml">The HTML body.</param>
/// <param name="BodyText">The text body.</param>
/// <param name="IsActive">Whether it is used.</param>
public sealed record NotificationTemplateDto(Guid Id, Guid? TenantId, string EventKey, string Locale, string Subject, string BodyHtml, string? BodyText, bool IsActive);
