// <copyright file="DownloadSwissVatExportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Downloads a stored XML export ("GET /api/v1/swiss-vat/exports/{id}/download").
/// </summary>
/// <param name="Id">The export.</param>
public sealed record DownloadSwissVatExportQuery(Guid Id) : IQuery<LedgerExportFile>;
