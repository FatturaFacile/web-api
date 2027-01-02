// <copyright file="CrmConsentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>A consent of the history.</summary>
/// <param name="Id">The ledger entry.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="LeadId">The lead.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="Status">Granted or withdrawn.</param>
/// <param name="Source">Where it came from.</param>
/// <param name="CapturedAt">When it was given.</param>
/// <param name="Evidence">The evidence.</param>
/// <param name="RecordedByUserId">Who recorded it.</param>
/// <param name="CreatedAt">When it was recorded.</param>
public sealed record CrmConsentDto(
    Guid Id,
    Guid? ContactId,
    Guid? LeadId,
    string Channel,
    string Purpose,
    string Status,
    string Source,
    DateTime CapturedAt,
    string? Evidence,
    Guid? RecordedByUserId,
    DateTime? CreatedAt);
