// <copyright file="ListAuditArchiveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// Reads the archive of the audit entries carried by restored backups: without a restore the list of the restores, with one the
/// archived entries (a page at a time) and, with "verify", the verification of their chain.
/// </summary>
/// <param name="RestoreId">The restore.</param>
/// <param name="Cursor">The offset of the page.</param>
/// <param name="Limit">The page size (1 to 500, 100 by default).</param>
/// <param name="Verify">Whether to verify the archived chain ("1", "true", "0", "false").</param>
public sealed record ListAuditArchiveQuery(string? RestoreId, string? Cursor, string? Limit, string? Verify) : IQuery<AuditArchiveResult>;
