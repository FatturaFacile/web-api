// <copyright file="TransferPricingRunVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>The codes of the allocation runs; the client translates them.</summary>
public static class TransferPricingRunVocabulary
{
    /// <summary>A stored simulation that was not saved as final.</summary>
    public const string Draft = "DRAFT";

    /// <summary>A stored simulation that can still be changed.</summary>
    public const string Simulated = "SIMULATED";

    /// <summary>A run whose invoices were issued.</summary>
    public const string Invoiced = "INVOICED";

    /// <summary>An approved run.</summary>
    public const string Approved = "APPROVED";

    /// <summary>A reversed or discarded run.</summary>
    public const string Reversed = "REVERSED";

    /// <summary>A periodic recharge of costs.</summary>
    public const string Regular = "REGULAR";

    /// <summary>A year-end transfer pricing adjustment.</summary>
    public const string YearEndAdjustment = "YEAR_END_ADJUSTMENT";

    /// <summary>The period kind of a run that does not state one.</summary>
    public const string Monthly = "MONTHLY";

    /// <summary>The status of an issued run invoice.</summary>
    public const string InvoiceIssued = "ISSUED";

    /// <summary>The status of a credited run invoice.</summary>
    public const string InvoiceCredited = "CREDITED";

    /// <summary>A direct cost the mark-up applies to.</summary>
    public const string EligibleDirect = "ELIGIBLE_DIRECT";

    /// <summary>An indirect cost the mark-up applies to.</summary>
    public const string EligibleIndirect = "ELIGIBLE_INDIRECT";

    /// <summary>A shareholder activity, never recharged.</summary>
    public const string ShareholderExcluded = "SHAREHOLDER_COST_EXCLUDED";

    /// <summary>A third party cost recharged without mark-up.</summary>
    public const string PassThrough = "PASS_THROUGH_NO_MARKUP";

    /// <summary>The source type of a line that comes from the controlling ledger.</summary>
    public const string LedgerSource = "analytical_ledger_entry";
}
