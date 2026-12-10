// <copyright file="CreateAuditExportResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// The answer of a request to export the audit ledger.
/// </summary>
/// <param name="Export">The export.</param>
/// <param name="Created">Whether the request created the export; <see langword="false"/> when the idempotency key returned the first one.</param>
public sealed record CreateAuditExportResult(AuditExportDto Export, bool Created);
