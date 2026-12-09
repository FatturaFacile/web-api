// <copyright file="AcademyErpEventNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// An ERP domain event offered to the Academy. A module that raises business events publishes this notification so that
/// started missions waiting for it are completed.
/// </summary>
/// <param name="TenantId">The tenant the event happened in.</param>
/// <param name="EventName">The event name, for example "sales.order.created".</param>
/// <param name="Payload">The event payload.</param>
public sealed record AcademyErpEventNotification(Guid TenantId, string EventName, JsonElement Payload) : INotification;
