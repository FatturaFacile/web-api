// <copyright file="ExportTimeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Exports the daily records of a period as the legal working time file (LUL for Italy, SECO for Switzerland).</summary>
/// <param name="EmployeeId">The user, or null for the whole company.</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
/// <param name="Format">The format, see <see cref="TimeExportFormats"/>.</param>
/// <param name="Jurisdiction">IT or CH.</param>
public sealed record ExportTimeQuery(Guid? EmployeeId, DateOnly? From, DateOnly? To, string? Format, string? Jurisdiction) : IRequest<TimeExportFile>;
