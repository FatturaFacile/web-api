// <copyright file="ExportCamtCsvQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Exports movements of account statements as CSV; nothing is stored.</summary>
/// <param name="Files">The files.</param>
/// <param name="Rows">The numbers of the rows to export, as returned by the reading of the same files; all when omitted.</param>
public sealed record ExportCamtCsvQuery(IReadOnlyList<CamtFile> Files, IReadOnlyList<int>? Rows) : IRequest<LedgerExportFile>;
