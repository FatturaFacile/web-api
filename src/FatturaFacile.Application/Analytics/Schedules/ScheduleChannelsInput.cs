// <copyright file="ScheduleChannelsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The delivery channels of a request.</summary>
/// <param name="Email">Whether to send e-mail.</param>
/// <param name="TelegramChatIds">The Telegram chats.</param>
/// <param name="DmsFolderId">The documents folder.</param>
/// <param name="WebhookUrl">The signed webhook.</param>
public sealed record ScheduleChannelsInput(bool? Email, IReadOnlyList<string>? TelegramChatIds, string? DmsFolderId, string? WebhookUrl);
