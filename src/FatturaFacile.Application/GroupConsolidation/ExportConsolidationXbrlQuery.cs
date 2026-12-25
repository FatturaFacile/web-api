// <copyright file="ExportConsolidationXbrlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Writes the final balances and the totals as an XBRL instance.</summary>
/// <param name="PerimeterId">The perimeter.</param>
public sealed record ExportConsolidationXbrlQuery(Guid PerimeterId) : IQuery<GroupExportFile>;
