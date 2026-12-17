// <copyright file="GetCmmsParetoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Reads the failure Pareto.</summary>
/// <param name="Scope">The period and asset.</param>
/// <param name="By">"asset" (default) or "cause".</param>
public sealed record GetCmmsParetoQuery(CmmsReportScope Scope, string? By) : IRequest<IReadOnlyList<CmmsParetoRowDto>>;
