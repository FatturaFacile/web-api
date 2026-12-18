// <copyright file="ReconciliationSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The headline figures of a reconciliation.</summary>
/// <param name="Employees">The employees checked.</param>
/// <param name="BlockingAnomalies">The blocking anomalies.</param>
/// <param name="WarningAnomalies">The warnings.</param>
/// <param name="CanLock">Whether the month can be locked without an override.</param>
/// <param name="Locked">Whether the month is locked.</param>
public sealed record ReconciliationSummaryDto(int Employees, int BlockingAnomalies, int WarningAnomalies, bool CanLock, bool Locked);
