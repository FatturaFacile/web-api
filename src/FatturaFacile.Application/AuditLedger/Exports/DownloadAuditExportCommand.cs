// <copyright file="DownloadAuditExportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Downloads the package of a completed export and records the download in the audit ledger.
/// </summary>
/// <param name="Id">The id of the export.</param>
public sealed record DownloadAuditExportCommand(string Id) : ICommand<AuditExportDownload>, ITransactionalRequest;
