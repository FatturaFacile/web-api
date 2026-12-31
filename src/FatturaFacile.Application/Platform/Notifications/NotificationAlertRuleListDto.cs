// <copyright file="NotificationAlertRuleListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The rules of the company and the figures they can watch.</summary>
/// <param name="Rules">The rules.</param>
/// <param name="Metrics">The figures.</param>
public sealed record NotificationAlertRuleListDto(IReadOnlyList<NotificationAlertRuleDto> Rules, IReadOnlyList<string> Metrics);
