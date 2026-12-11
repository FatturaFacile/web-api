// <copyright file="ExportLotRecallQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Exports the recall dossier of a lot. Needs the "inventory.lots.recall" permission.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="Format">"csv" (the default); "pdf" is not available yet.</param>
public sealed record ExportLotRecallQuery(Guid Id, string? Format) : IQuery<LotRecallExportFile>;
