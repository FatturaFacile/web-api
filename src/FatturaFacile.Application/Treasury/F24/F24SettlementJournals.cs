// <copyright file="F24SettlementJournals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The journal entries the quietanza posted.</summary>
/// <param name="SettlementJournalId">The entry of the debit lines.</param>
/// <param name="CompensationJournalId">The entry of the compensated credits.</param>
public sealed record F24SettlementJournals(Guid? SettlementJournalId, Guid? CompensationJournalId);
