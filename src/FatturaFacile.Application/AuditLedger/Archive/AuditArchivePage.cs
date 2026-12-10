// <copyright file="AuditArchivePage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// A page of the archived entries of a restore.
/// </summary>
/// <param name="Entries">The entries.</param>
/// <param name="NextCursor">The offset of the next page, or <see langword="null"/> after the last one.</param>
/// <param name="RestoreId">The restore.</param>
/// <param name="Verification">The verification of the archived chain, when requested.</param>
public sealed record AuditArchivePage(IReadOnlyList<AuditEntryDto> Entries, string? NextCursor, Guid RestoreId, AuditVerificationDto? Verification);
