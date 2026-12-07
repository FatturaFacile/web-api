// <copyright file="AuditTrailRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// One event in the life of a journal: who did what to which journal and when.
/// </summary>
/// <param name="OccurredAt">The instant of the event, ISO 8601 in UTC.</param>
/// <param name="Event">The event, see <see cref="AuditTrailEvents"/>.</param>
/// <param name="UserId">The user who caused the event, if known.</param>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="JournalNumber">The progressive libro giornale number, once assigned.</param>
/// <param name="JournalType">The journal type.</param>
/// <param name="Status">The current status of the journal.</param>
/// <param name="Description">The description of the journal.</param>
/// <param name="Amount">The total of the journal in the accounting currency, with four decimals.</param>
public sealed record AuditTrailRowDto(
    string OccurredAt,
    string Event,
    Guid? UserId,
    Guid JournalEntryId,
    string EntryNumber,
    int? JournalNumber,
    string JournalType,
    string Status,
    string Description,
    string Amount);
