// <copyright file="AuditEntryPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// A page of entries of the audit ledger.
/// </summary>
/// <param name="Entries">The entries.</param>
/// <param name="NextCursor">The cursor of the next page, or <see langword="null"/> after the last one.</param>
/// <param name="Limit">The page size that was applied.</param>
public sealed record AuditEntryPage(IReadOnlyList<AuditEntryDto> Entries, string? NextCursor, int Limit);
