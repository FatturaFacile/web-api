// <copyright file="ListNotificationDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Lists the delivery register of the signed-in user, newest first.</summary>
/// <param name="Status">The state.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Category">The category.</param>
/// <param name="EventKey">The event.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListNotificationDeliveriesQuery(string? Status, string? Channel, string? Category, string? EventKey, int? Page, int? PerPage) : IRequest<GridPagedResult<NotificationDeliveryDto>>;
