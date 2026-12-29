// <copyright file="AeoScore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BondedWarehouses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The AEO compliance score of the audits of the last 90 days.
/// </summary>
public static class AeoScore
{
    /// <summary>The number of days the score and the dashboard look back.</summary>
    public const int WindowDays = 90;

    /// <summary>Weighs the audits: matched 1, minor variance 0.5, critical 0; 100 when nothing was audited.</summary>
    /// <param name="audits">The audits of the window.</param>
    /// <returns>The score.</returns>
    public static decimal Of(IReadOnlyList<AeoComplianceAudit> audits)
    {
        ArgumentNullException.ThrowIfNull(audits);
        if (audits.Count == 0)
        {
            return 100m;
        }

        var points = audits.Sum(a => a.DiscrepancyStatus switch
        {
            BondedWarehouseVocabulary.DiscrepancyMatched => 1m,
            BondedWarehouseVocabulary.DiscrepancyMinor => 0.5m,
            _ => 0m,
        });
        return Math.Round(points / audits.Count * 100m, 1, MidpointRounding.AwayFromZero);
    }
}
