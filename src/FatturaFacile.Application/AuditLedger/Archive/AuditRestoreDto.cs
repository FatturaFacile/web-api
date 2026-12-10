// <copyright file="AuditRestoreDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Archive;

/// <summary>
/// A restore that brought audit entries into the archive.
/// </summary>
/// <param name="RestoreId">The restore.</param>
/// <param name="ArchivedAt">When its entries were archived (ISO 8601).</param>
/// <param name="Entries">The number of archived entries.</param>
public sealed record AuditRestoreDto(Guid RestoreId, string? ArchivedAt, int Entries);
