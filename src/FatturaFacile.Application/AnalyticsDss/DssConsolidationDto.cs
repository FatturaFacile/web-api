// <copyright file="DssConsolidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The outcome of a consolidation.</summary>
/// <param name="DocumentsProjected">The source documents behind the analytical figures.</param>
/// <param name="Reconciliation">The reconciliation.</param>
public sealed record DssConsolidationDto(int DocumentsProjected, DssReconciliationDto Reconciliation);
