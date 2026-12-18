// <copyright file="HcmPayrollReadinessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>Whether a payroll month is ready to be locked.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="ClosingStatus">The state of the monthly closing: open, closed or reopened.</param>
/// <param name="BlockingAnomalies">The blocking anomalies.</param>
/// <param name="WarningAnomalies">The warnings.</param>
/// <param name="Ready">Whether no blocking anomaly remains.</param>
public sealed record HcmPayrollReadinessDto(int Year, int Month, string ClosingStatus, int BlockingAnomalies, int WarningAnomalies, bool Ready);
