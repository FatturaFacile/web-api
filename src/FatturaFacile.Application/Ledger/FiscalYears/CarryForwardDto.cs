// <copyright file="CarryForwardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// The opening entry a carry-forward posted.
/// </summary>
/// <param name="JournalEntryId">The journal identifier, or <see langword="null"/> when nothing was carried forward.</param>
/// <param name="EntryNumber">The entry number, or <see langword="null"/> when nothing was carried forward.</param>
public sealed record CarryForwardDto(Guid? JournalEntryId, string? EntryNumber);
