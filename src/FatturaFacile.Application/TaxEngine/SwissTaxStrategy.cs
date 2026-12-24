// <copyright file="SwissTaxStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Switzerland (AFC / ESTV): service period split and the mail-order regime (Art. 7 para. 3 lit. b MWSTG).</summary>
public sealed class SwissTaxStrategy : ICrossBorderTaxStrategy
{
    /// <inheritdoc/>
    public string Key => "ch_estv";

    /// <inheritdoc/>
    public bool Supports(TaxTreatment treatment)
    {
        ArgumentNullException.ThrowIfNull(treatment);
        return string.Equals(treatment.Input.SellerCountry, "CH", StringComparison.Ordinal) || string.Equals(treatment.Regime, TaxRegimes.ChMailOrder, StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    public TaxRefinement Refine(TaxTreatment treatment)
    {
        ArgumentNullException.ThrowIfNull(treatment);
        var flags = new List<string>();
        var warnings = new List<string>();
        if (string.Equals(treatment.Regime, TaxRegimes.ChMailOrder, StringComparison.Ordinal))
        {
            flags.Add("mail_order");
            flags.Add("swiss_vat_settlement");
            warnings.Add("ch_mail_order_registration_required");
        }

        if (treatment.ProRata.IsProRataSplit)
        {
            flags.Add("split_by_service_period");
        }

        return new TaxRefinement(flags, warnings);
    }
}
