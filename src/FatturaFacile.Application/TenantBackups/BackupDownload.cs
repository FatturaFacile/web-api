// <copyright file="BackupDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// The plain ZIP of a completed backup.
/// </summary>
/// <param name="FileName">The name the client saves the file under.</param>
/// <param name="Content">The ZIP.</param>
public sealed record BackupDownload(string FileName, ReadOnlyMemory<byte> Content);
