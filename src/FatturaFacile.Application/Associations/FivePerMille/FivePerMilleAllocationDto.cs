// <copyright file="FivePerMilleAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>An amount of the 5x1000 received.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReferenceYear">The reference year.</param>
/// <param name="ReceivedOn">The day it was received.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="Notes">The notes.</param>
/// <param name="JournalEntryId">The ledger entry.</param>
/// <param name="CreatedAt">When it was recorded (UTC).</param>
public sealed record FivePerMilleAllocationDto(
    Guid Id,
    string ReferenceYear,
    DateOnly ReceivedOn,
    decimal Amount,
    string? PaymentMethod,
    string? Notes,
    Guid? JournalEntryId,
    DateTime? CreatedAt);
