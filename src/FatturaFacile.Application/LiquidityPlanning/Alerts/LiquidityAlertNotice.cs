// <copyright file="LiquidityAlertNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>A notification of a liquidity alert: the dashboard notice and, when enabled, the mail.</summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="AlertId">The alert.</param>
/// <param name="Severity">The severity: info, warning or critical.</param>
/// <param name="Locale">The locale of the texts.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The message.</param>
/// <param name="Subject">The subject of the mail: the severity and the title.</param>
/// <param name="Link">The page of the client the notice points to.</param>
/// <param name="EmailEnabled">Whether the mail is sent.</param>
/// <param name="Recipients">The addresses of the mail; empty means the owners and administrators of the company.</param>
public sealed record LiquidityAlertNotice(
    Guid? TenantId,
    Guid AlertId,
    string Severity,
    string Locale,
    string Title,
    string Body,
    string Subject,
    string Link,
    bool EmailEnabled,
    IReadOnlyList<string> Recipients);
