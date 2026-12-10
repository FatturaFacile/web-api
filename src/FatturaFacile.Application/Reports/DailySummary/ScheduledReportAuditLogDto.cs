// <copyright file="ScheduledReportAuditLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// An entry of the scheduled report audit trail as the API returns it.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The user the event concerns.</param>
/// <param name="DeliveryId">The delivery the event concerns.</param>
/// <param name="EventType">The event.</param>
/// <param name="RecipientEmail">The recipient address.</param>
/// <param name="PeriodKey">The period key.</param>
/// <param name="MessageId">The message identifier of the mail provider.</param>
/// <param name="ProviderStatus">The state the provider reported.</param>
/// <param name="IpAddress">The client address.</param>
/// <param name="Metadata">The details.</param>
/// <param name="OccurredAt">When the event happened.</param>
public sealed record ScheduledReportAuditLogDto(
    Guid Id,
    Guid? TenantId,
    Guid? UserId,
    Guid? DeliveryId,
    string EventType,
    string? RecipientEmail,
    string? PeriodKey,
    string? MessageId,
    string? ProviderStatus,
    string? IpAddress,
    IReadOnlyDictionary<string, JsonElement>? Metadata,
    DateTime OccurredAt);
