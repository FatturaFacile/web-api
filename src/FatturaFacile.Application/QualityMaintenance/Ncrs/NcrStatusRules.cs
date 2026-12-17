// <copyright file="NcrStatusRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>The status of the quality module is authoritative; the extended status only refines the open phases.</summary>
public static class NcrStatusRules
{
    /// <summary>Gets the effective status.</summary>
    /// <param name="status">The status of the quality module.</param>
    /// <param name="extended">The extended status, when the non-conformity has details.</param>
    /// <returns>The effective status.</returns>
    public static string Effective(string status, string? extended)
    {
        bool Is(string value) => string.Equals(extended, value, StringComparison.Ordinal);
        bool Base(string value) => string.Equals(status, value, StringComparison.Ordinal);
        if (Base(QualityVocabulary.Closed) || Base(QualityVocabulary.Cancelled))
        {
            return status;
        }

        var early = extended is null || Is(QmcVocabulary.Draft) || Is(QmcVocabulary.Open);
        if (Base(QualityVocabulary.Investigating) || Base(QualityVocabulary.RcaInProgress))
        {
            return early ? QmcVocabulary.UnderInvestigation : extended!;
        }

        if (Base(QualityVocabulary.Containment))
        {
            return early || Is(QmcVocabulary.UnderInvestigation) ? QmcVocabulary.ContainmentApplied : extended!;
        }

        var behindCapa = Base(QualityVocabulary.CapaInProgress) && (early || Is(QmcVocabulary.UnderInvestigation) || Is(QmcVocabulary.ContainmentApplied));
        return behindCapa || Base(QualityVocabulary.Verification) ? status : extended ?? status;
    }
}
