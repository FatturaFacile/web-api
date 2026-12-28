// <copyright file="GetDailyCorrispettiviQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The takings of a day: frozen rows when closed, computed otherwise.</summary>
/// <param name="Date">The day, as yyyy-MM-dd.</param>
public sealed record GetDailyCorrispettiviQuery(string Date) : IRequest<DailyCorrispettiviDto>;
