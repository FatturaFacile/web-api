// <copyright file="CpqAuditEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Quotes;

/// <summary>
/// An event of the trail of a quote.
/// </summary>
/// <param name="Sequence">The position in the chain.</param>
/// <param name="Event">The event name.</param>
/// <param name="Actor">The actor.</param>
/// <param name="IpAddress">The address.</param>
/// <param name="OccurredAt">The time of the event.</param>
/// <param name="EventHash">The hash of the event.</param>
public sealed record CpqAuditEventDto(int Sequence, string Event, string? Actor, string? IpAddress, DateTime OccurredAt, string EventHash);
