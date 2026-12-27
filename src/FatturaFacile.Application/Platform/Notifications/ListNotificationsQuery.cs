// <copyright file="ListNotificationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Lists the inbox, newest first.</summary>
/// <param name="Unread">Only unread entries.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, at most 100.</param>
public sealed record ListNotificationsQuery(bool? Unread, int? Page, int? PerPage) : IRequest<NotificationPageDto>;
