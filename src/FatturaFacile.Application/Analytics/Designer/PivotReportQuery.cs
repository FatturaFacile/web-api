// <copyright file="PivotReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>The matrix of a report that is not saved.</summary>
/// <param name="Document">The definition.</param>
public sealed record PivotReportQuery(ReportDocument Document) : IQuery<PivotResultDto>;
