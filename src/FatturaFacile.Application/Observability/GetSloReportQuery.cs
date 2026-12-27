// <copyright file="GetSloReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The SLO report of every component.</summary>
public sealed record GetSloReportQuery : IRequest<IReadOnlyList<SloReportDto>>;
