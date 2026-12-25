// <copyright file="PivotDesignedReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>The matrix of a saved report.</summary>
/// <param name="Id">The report.</param>
public sealed record PivotDesignedReportQuery(Guid Id) : IQuery<PivotResultDto>;
