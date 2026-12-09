// <copyright file="ExportEnasarcoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Exports the Enasarco payment trace of a year or of one quarter: the approved, invoiced and paid statements by the quarter of
/// their period.
/// </summary>
/// <param name="Year">The year, 2000 to 2100.</param>
/// <param name="Quarter">The quarter, 1 to 4; the whole year when blank.</param>
/// <param name="Locale">The language of the headers: "it", "en", "de" or "fr"; any other value means "it".</param>
public sealed record ExportEnasarcoQuery(string? Year, string? Quarter, string? Locale) : IRequest<AgentExportFile>;
