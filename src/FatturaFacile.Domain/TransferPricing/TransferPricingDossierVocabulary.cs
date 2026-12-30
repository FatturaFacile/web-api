// <copyright file="TransferPricingDossierVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>The codes of the dossiers.</summary>
public static class TransferPricingDossierVocabulary
{
    /// <summary>A dossier of one run.</summary>
    public const string RunScope = "RUN";

    /// <summary>A dossier of a fiscal year.</summary>
    public const string FiscalYearScope = "FISCAL_YEAR";

    /// <summary>Generated and not yet verified.</summary>
    public const string Generated = "GENERATED";

    /// <summary>Verified.</summary>
    public const string Verified = "VERIFIED";

    /// <summary>Locked with its approved run.</summary>
    public const string Locked = "LOCKED";
}
