// <copyright file="ScheduledReportDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// A scheduled report delivery as the API returns it.
/// </summary>
/// <param name="Id">The delivery.</param>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The recipient user.</param>
/// <param name="RecipientEmail">The recipient address.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="PeriodKey">The period key.</param>
/// <param name="Language">The language.</param>
/// <param name="IsTest">Whether it is a test report.</param>
/// <param name="Status">The state.</param>
/// <param name="MessageId">The message identifier of the mail provider.</param>
/// <param name="ProviderStatus">The state the provider reported.</param>
/// <param name="ErrorMessage">The error of a failed delivery.</param>
/// <param name="QueuedAt">When it was queued.</param>
/// <param name="SentAt">When it was sent.</param>
/// <param name="OpenedAt">When it was first opened.</param>
/// <param name="ClickedAt">When a link was first followed.</param>
/// <param name="OpenCount">How many times it was opened.</param>
/// <param name="ClickCount">How many links were followed.</param>
/// <param name="CreatedAt">When the record was created.</param>
public sealed record ScheduledReportDeliveryDto(
    Guid Id,
    Guid? TenantId,
    Guid UserId,
    string RecipientEmail,
    string Frequency,
    string PeriodKey,
    string Language,
    bool IsTest,
    string Status,
    string? MessageId,
    string? ProviderStatus,
    string? ErrorMessage,
    DateTime QueuedAt,
    DateTime? SentAt,
    DateTime? OpenedAt,
    DateTime? ClickedAt,
    int OpenCount,
    int ClickCount,
    DateTime? CreatedAt);
