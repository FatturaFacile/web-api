// <copyright file="GeneralLedgerExportOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// The result of the general ledger export: the JSON listing, or the CSV file.
/// </summary>
/// <param name="Data">The listing, when JSON was asked for.</param>
/// <param name="File">The CSV file, when CSV was asked for.</param>
public sealed record GeneralLedgerExportOutcome(GeneralLedgerExportDto? Data, LedgerExportFile? File);
