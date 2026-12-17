// <copyright file="ListInstrumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Lists the instruments by next due date.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Calibration">overdue or due_soon.</param>
public sealed record ListInstrumentsQuery(GridRequest Grid, string? Status, string? Calibration) : IRequest<GridResult<InstrumentDto>>;
