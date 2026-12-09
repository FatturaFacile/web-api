// <copyright file="ExportCuQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Exports the commissions paid in a year for the Certificazione Unica (cash principle: only the statements paid in the year).
/// </summary>
/// <param name="Year">The year, 2000 to 2100.</param>
/// <param name="Locale">The language of the headers: "it", "en", "de" or "fr"; any other value means "it".</param>
public sealed record ExportCuQuery(string? Year, string? Locale) : IRequest<AgentExportFile>;
