// <copyright file="ItalianFiscalInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// Everything the Italian fiscal calculator needs, with the request and tenant defaults already resolved.
/// </summary>
/// <param name="Lines">The lines.</param>
public sealed record ItalianFiscalInput(IReadOnlyList<ItalianFiscalLine> Lines)
{
    /// <summary>Gets the fiscal regime.</summary>
    public string Regime { get; init; } = ItalianFiscalCatalog.DefaultRegime;

    /// <summary>Gets a value indicating whether the split payment applies.</summary>
    public bool SplitPayment { get; init; }

    /// <summary>Gets a value indicating whether the reverse charge applies.</summary>
    public bool ReverseCharge { get; init; }

    /// <summary>Gets the social security fund.</summary>
    public ItalianFiscalFund? Fund { get; init; }

    /// <summary>Gets the withholding tax.</summary>
    public ItalianFiscalWithholding? Withholding { get; init; }

    /// <summary>Gets the ENASARCO contribution.</summary>
    public ItalianFiscalEnasarco? Enasarco { get; init; }

    /// <summary>Gets a value indicating whether the stamp duty is charged to the customer.</summary>
    public bool StampDutyChargedToCustomer { get; init; } = true;

    /// <summary>Gets the VAT payability (I, D or S).</summary>
    public string VatPayability { get; init; } = "I";
}
