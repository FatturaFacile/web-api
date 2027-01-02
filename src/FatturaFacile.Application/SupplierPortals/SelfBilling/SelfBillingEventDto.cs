// <copyright file="SelfBillingEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>One entry of a history.</summary>
/// <param name="Id">The id.</param>
/// <param name="Event">The event.</param>
/// <param name="FromStatus">The from status.</param>
/// <param name="ToStatus">The to status.</param>
/// <param name="ActorId">The actor id.</param>
/// <param name="ActorType">The actor type.</param>
/// <param name="Payload">The payload.</param>
/// <param name="CreatedAt">The created at.</param>
public sealed record SelfBillingEventDto(Guid Id, string Event, string? FromStatus, string? ToStatus, Guid? ActorId, string ActorType, JsonElement? Payload, DateTime? CreatedAt);
