// <copyright file="ClmObligationSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The counters of the obligation compliance dashboard.
/// </summary>
/// <param name="Total">The number of obligations.</param>
/// <param name="Pending">The pending ones.</param>
/// <param name="InProgress">The ones in progress.</param>
/// <param name="Completed">The completed ones.</param>
/// <param name="Overdue">The overdue ones.</param>
/// <param name="Waived">The waived ones.</param>
/// <param name="ComplianceRatePct">The share of completed obligations among the ones that were not waived, in percent.</param>
public sealed record ClmObligationSummaryDto(int Total, int Pending, int InProgress, int Completed, int Overdue, int Waived, decimal ComplianceRatePct);
