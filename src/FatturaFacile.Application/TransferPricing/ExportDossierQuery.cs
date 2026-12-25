// <copyright file="ExportDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Exports a dossier.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="Format">The format; PDF by default.</param>
/// <param name="Section">The section; all by default.</param>
public sealed record ExportDossierQuery(Guid Id, string? Format, string? Section) : IQuery<LedgerExportFile>;
