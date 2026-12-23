// <copyright file="TaxDeterminationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The facts of one document line the decision matrix works on; the supply date is the start of the service period.</summary>
public sealed record TaxDeterminationInput
{
    /// <summary>Gets the country of the seller.</summary>
    public required string SellerCountry { get; init; }

    /// <summary>Gets the country of departure.</summary>
    public required string ShipFromCountry { get; init; }

    /// <summary>Gets the destination country.</summary>
    public required string ShipToCountry { get; init; }

    /// <summary>Gets the buyer type, see <see cref="TaxBuyerTypes"/>.</summary>
    public required string BuyerType { get; init; }

    /// <summary>Gets the product tax group, see <see cref="TaxProductGroups"/>.</summary>
    public required string ProductGroup { get; init; }

    /// <summary>Gets the net amount.</summary>
    public required decimal NetAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the invoice date.</summary>
    public required DateOnly InvoiceDate { get; init; }

    /// <summary>Gets the first day of the service period.</summary>
    public DateOnly? ServiceStart { get; init; }

    /// <summary>Gets the last day of the service period.</summary>
    public DateOnly? ServiceEnd { get; init; }

    /// <summary>Gets a value indicating whether the VAT number of the buyer is valid in VIES.</summary>
    public bool? BuyerViesValid { get; init; }

    /// <summary>Gets the language of the document wording.</summary>
    public string? DocumentLanguage { get; init; }

    /// <summary>Gets the forced state of the OSS threshold.</summary>
    public bool? OssThresholdExceeded { get; init; }

    /// <summary>Gets the forced state of the mail-order threshold.</summary>
    public bool? MailOrderThresholdExceeded { get; init; }

    /// <summary>Gets the value of the consignment in euro.</summary>
    public decimal? ConsignmentValueEur { get; init; }

    /// <summary>Gets the import tax of the consignment in francs.</summary>
    public decimal? ConsignmentTaxChf { get; init; }

    /// <summary>Gets the allocation method, see <see cref="TaxAllocationMethods"/>.</summary>
    public string AllocationMethod { get; init; } = TaxAllocationMethods.DayCount;

    /// <summary>Gets the first day of the supply.</summary>
    public DateOnly PeriodStart => ServiceStart ?? InvoiceDate;

    /// <summary>Gets the last day of the supply, never before the first.</summary>
    public DateOnly PeriodEnd
    {
        get
        {
            var end = ServiceEnd ?? PeriodStart;
            return end < PeriodStart ? PeriodStart : end;
        }
    }

    /// <summary>Gets a value indicating whether the buyer is a business.</summary>
    public bool IsBusinessBuyer => string.Equals(BuyerType, TaxBuyerTypes.Business, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether a business buyer has a valid VIES number.</summary>
    public bool HasValidVies => IsBusinessBuyer && BuyerViesValid == true;
}
