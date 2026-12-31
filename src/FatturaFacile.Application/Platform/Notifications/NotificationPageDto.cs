// <copyright file="NotificationPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Realtime;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>A page of the inbox.</summary>
/// <param name="Page">The entries.</param>
/// <param name="UnreadCount">The unread entries of the whole inbox.</param>
public sealed record NotificationPageDto(GridPagedResult<NotificationPayload> Page, int UnreadCount);
