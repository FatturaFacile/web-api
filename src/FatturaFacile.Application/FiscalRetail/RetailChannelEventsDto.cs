// <copyright file="RetailChannelEventsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A page of the channel feed.</summary>
/// <param name="Events">The events, oldest first.</param>
/// <param name="NextCursor">The value to send as "after" next time.</param>
public sealed record RetailChannelEventsDto(IReadOnlyList<RetailChannelEventDto> Events, int? NextCursor);
