// <copyright file="ListArubaTransmissionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the invoices sent or received through Aruba.</summary>
/// <param name="Direction">The direction: "in" or "out".</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Shows only this state.</param>
/// <param name="Search">Searches the file name, the SDI identifier, the number and the parties.</param>
/// <param name="From">Shows the invoices dated from this day.</param>
/// <param name="To">Shows the invoices dated up to this day.</param>
/// <param name="Imported">"1" or "true" shows the invoices that were imported, "0" or "false" the others.</param>
public sealed record ListArubaTransmissionsQuery(string Direction, GridRequest Grid, string? Status, string? Search, DateOnly? From, DateOnly? To, string? Imported)
    : IRequest<GridResult<ArubaTransmissionDto>>;
