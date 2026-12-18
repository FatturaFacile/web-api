// <copyright file="PayrollReconciliationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>A reconciliation with the paging of its anomalies, which the response carries as meta.</summary>
/// <param name="Reconciliation">The reconciliation.</param>
/// <param name="Page">The paging of the anomalies.</param>
public sealed record PayrollReconciliationResult(PayrollReconciliationDto Reconciliation, AnomalyPageDto Page);
