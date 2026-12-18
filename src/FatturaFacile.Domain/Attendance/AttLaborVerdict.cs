// <copyright file="AttLaborVerdict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The outcome of the labour law evaluation of a day.</summary>
/// <param name="Anomalies">The findings.</param>
/// <param name="RequiredBreakMinutes">The break the law requires.</param>
/// <param name="DeductedBreakMinutes">The missing break deducted from the worked time.</param>
/// <param name="NetWorkedMinutes">The worked minutes after the deduction.</param>
/// <param name="UeberstundenMinutes">The contractual overtime above the weekly contract, up to the legal cap (art. 321c CO).</param>
/// <param name="UeberzeitMinutes">The statutory overtime above the legal cap (art. 12 and 13 ArG).</param>
/// <param name="ItalianOvertimeMinutes">The Italian overtime above the contractual week.</param>
/// <param name="MealVoucherEligible">Whether the day earns a meal voucher.</param>
public sealed record AttLaborVerdict(
    IReadOnlyList<AttLaborAnomaly> Anomalies,
    int RequiredBreakMinutes,
    int DeductedBreakMinutes,
    int NetWorkedMinutes,
    int UeberstundenMinutes,
    int UeberzeitMinutes,
    int ItalianOvertimeMinutes,
    bool MealVoucherEligible)
{
    /// <summary>Gets the compliance status of the day.</summary>
    public string Status => Anomalies.Any(a => a.IsViolation) ? AttComplianceStatuses.Violation : Lesser(Anomalies.Count);

    private static string Lesser(int findings) => findings > 0 ? AttComplianceStatuses.Warning : AttComplianceStatuses.Compliant;
}
