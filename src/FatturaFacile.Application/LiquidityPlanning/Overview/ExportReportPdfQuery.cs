// <copyright file="ExportReportPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Exports the board and bank report as a PDF.</summary>
public sealed record ExportReportPdfQuery : OverviewFields, IQuery<LiquidityFileDto>;
