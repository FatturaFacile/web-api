// <copyright file="GetCmmsReliabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Reads the reliability of every asset.</summary>
/// <param name="Scope">The period and asset.</param>
/// <param name="AssetLevel">The hierarchy level to list.</param>
public sealed record GetCmmsReliabilityQuery(CmmsReportScope Scope, string? AssetLevel) : IRequest<IReadOnlyList<CmmsAssetReliabilityDto>>;
