// <copyright file="PrivacyDsrEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// A step in the history of a data subject request.
/// </summary>
/// <param name="Id">The event identifier.</param>
/// <param name="RequestId">The request.</param>
/// <param name="Event">The event name.</param>
/// <param name="FromStatus">The status before.</param>
/// <param name="ToStatus">The status after.</param>
/// <param name="ActorId">The acting user.</param>
/// <param name="Note">The note.</param>
/// <param name="CreatedAt">When the event happened.</param>
public sealed record PrivacyDsrEventDto(Guid Id, Guid RequestId, string Event, string? FromStatus, string? ToStatus, Guid? ActorId, string? Note, DateTime? CreatedAt);
