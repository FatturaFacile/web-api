// <copyright file="GetCmmsCostsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Reads the maintenance costs.</summary>
/// <param name="Scope">The period.</param>
public sealed record GetCmmsCostsQuery(CmmsReportScope Scope) : IRequest<CmmsCostReportDto>;
