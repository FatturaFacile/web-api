// <copyright file="TenantBackupGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.TenantBackups;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// The columns of the backup grid.
/// </summary>
public static class TenantBackupGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<TenantBackup> Map { get; } = new GridColumnMap<TenantBackup>()
        .Add("id", b => b.Id)
        .Add("filename", b => b.Filename)
        .Add("status", b => b.Status)
        .Add("file_size_bytes", b => b.FileSizeBytes)
        .Add("completed_at", b => b.CompletedAt)
        .Add("created_at", b => b.CreatedAt);
}
