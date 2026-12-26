// <copyright file="ScheduleChannelsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The delivery channels of a schedule.</summary>
/// <param name="Email">Whether it sends e-mail.</param>
/// <param name="TelegramChatIds">The Telegram chats.</param>
/// <param name="DmsFolderId">The documents folder.</param>
/// <param name="WebhookUrl">The signed webhook.</param>
public sealed record ScheduleChannelsDto(bool Email, IReadOnlyList<string> TelegramChatIds, Guid? DmsFolderId, string? WebhookUrl);
