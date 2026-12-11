// <copyright file="JournalEntryRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A ledger entry posted by a document or deposit of a chain.
/// </summary>
/// <param name="Source">What posted it: invoice, deposit_receipt or deposit_resolution.</param>
/// <param name="DocumentId">The invoice or deposit.</param>
/// <param name="DocumentNumber">Its number.</param>
/// <param name="JournalEntryId">The ledger entry.</param>
public sealed record JournalEntryRefDto(string Source, Guid DocumentId, string? DocumentNumber, Guid JournalEntryId);
