// <copyright file="AuditArchiveResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// The answer of the archive: the list of the restores, or the entries of one restore.
/// </summary>
/// <param name="Restores">The restores, when no restore was asked for.</param>
/// <param name="Page">The archived entries of the restore that was asked for.</param>
public sealed record AuditArchiveResult(IReadOnlyList<AuditRestoreDto>? Restores, AuditArchivePage? Page);
