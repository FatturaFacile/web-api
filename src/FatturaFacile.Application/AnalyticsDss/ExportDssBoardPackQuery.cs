// <copyright file="ExportDssBoardPackQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Renders the board pack; nothing is stored.</summary>
/// <param name="Filter">The global filter.</param>
/// <param name="Format">pdf (default) or xlsx.</param>
/// <param name="Locale">The language; that of the user when absent.</param>
public sealed record ExportDssBoardPackQuery(DssFilterInput Filter, string? Format, string? Locale) : IQuery<DssBoardPackFile>;
