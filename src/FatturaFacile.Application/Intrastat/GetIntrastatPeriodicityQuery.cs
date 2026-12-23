// <copyright file="GetIntrastatPeriodicityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Advises the periodicity of the declarations from a quarter on.</summary>
/// <param name="Year">The year of the quarter; required.</param>
/// <param name="Quarter">The quarter; required.</param>
public sealed record GetIntrastatPeriodicityQuery(int? Year, int? Quarter) : IRequest<IntrastatPeriodicityAdviceDto>;
