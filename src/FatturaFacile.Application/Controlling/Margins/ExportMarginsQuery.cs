// <copyright file="ExportMarginsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Exports the explorer rows as CSV or XLSX.</summary>
/// <param name="Filter">The query string.</param>
public sealed record ExportMarginsQuery(MarginFilter Filter) : IQuery<MarginFileDto>;
