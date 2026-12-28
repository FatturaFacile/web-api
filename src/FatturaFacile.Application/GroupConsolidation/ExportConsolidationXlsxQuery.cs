// <copyright file="ExportConsolidationXlsxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Writes the worksheet, the statements and the journals as a workbook.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ExportConsolidationXlsxQuery(Guid PerimeterId) : IQuery<GroupExportFile>;
