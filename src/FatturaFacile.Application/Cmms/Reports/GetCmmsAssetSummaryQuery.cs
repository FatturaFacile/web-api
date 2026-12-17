// <copyright file="GetCmmsAssetSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Reads the maintenance summary of an asset.</summary>
/// <param name="Id">The asset.</param>
/// <param name="Scope">The period of the reliability figures.</param>
public sealed record GetCmmsAssetSummaryQuery(Guid Id, CmmsReportScope Scope) : IRequest<CmmsAssetSummaryDto>;
