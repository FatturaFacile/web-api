// <copyright file="AuditExportDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// The package of a completed export.
/// </summary>
/// <param name="Content">The zip package.</param>
/// <param name="FileName">The download name.</param>
/// <param name="Sha256">The SHA-256 of the package.</param>
/// <param name="Signature">The signature of the package.</param>
public sealed record AuditExportDownload(ReadOnlyMemory<byte> Content, string FileName, string Sha256, string Signature);
