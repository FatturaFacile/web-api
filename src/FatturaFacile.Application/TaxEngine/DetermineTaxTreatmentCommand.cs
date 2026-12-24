// <copyright file="DetermineTaxTreatmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;
using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Determines the VAT treatment of a document line without saving anything.</summary>
public sealed record DetermineTaxTreatmentCommand : IRequest<TaxDeterminationDto>
{
    /// <summary>Gets the country of the seller.</summary>
    public string? SellerCountry { get; init; }

    /// <summary>Gets the country of departure; the seller's country when empty.</summary>
    public string? ShipFromCountry { get; init; }

    /// <summary>Gets the destination country.</summary>
    public string? ShipToCountry { get; init; }

    /// <summary>Gets the buyer type.</summary>
    public string? BuyerType { get; init; }

    /// <summary>Gets the product tax group.</summary>
    public string? ProductTaxGroup { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal? NetAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the invoice date.</summary>
    public DateOnly? InvoiceDate { get; init; }

    /// <summary>Gets the first day of the service period.</summary>
    public DateOnly? ServicePeriodStartDate { get; init; }

    /// <summary>Gets the last day of the service period.</summary>
    public DateOnly? ServicePeriodEndDate { get; init; }

    /// <summary>Gets the VIES validity of the buyer.</summary>
    public bool? BuyerViesValid { get; init; }

    /// <summary>Gets the VAT number of the buyer.</summary>
    public string? BuyerVatNumber { get; init; }

    /// <summary>Gets the language of the document.</summary>
    public string? DocumentLocale { get; init; }

    /// <summary>Gets the forced state of the OSS threshold.</summary>
    public bool? OssThresholdExceeded { get; init; }

    /// <summary>Gets the forced state of the mail-order threshold.</summary>
    public bool? ChMailOrderThresholdExceeded { get; init; }

    /// <summary>Gets the value of the consignment in euro.</summary>
    public decimal? ConsignmentValueEur { get; init; }

    /// <summary>Gets the import tax of the consignment in francs.</summary>
    public decimal? ConsignmentTaxChf { get; init; }

    /// <summary>Gets the allocation method.</summary>
    public string? AllocationMethod { get; init; }

    /// <summary>Builds the facts of the line from a validated command.</summary>
    /// <returns>The facts.</returns>
    public TaxDeterminationInput ToInput()
    {
        var seller = SellerCountry!.ToUpperInvariant();
        return new TaxDeterminationInput
        {
            SellerCountry = seller,
            ShipFromCountry = string.IsNullOrEmpty(ShipFromCountry) ? seller : ShipFromCountry.ToUpperInvariant(),
            ShipToCountry = ShipToCountry!.ToUpperInvariant(),
            BuyerType = BuyerType!,
            ProductGroup = ProductTaxGroup!,
            NetAmount = Math.Round(NetAmount!.Value, 2, MidpointRounding.AwayFromZero),
            Currency = Currency!.ToUpperInvariant(),
            InvoiceDate = InvoiceDate!.Value,
            ServiceStart = ServicePeriodStartDate,
            ServiceEnd = ServicePeriodEndDate,
            BuyerViesValid = BuyerViesValid,
            DocumentLanguage = string.IsNullOrEmpty(DocumentLocale) ? null : DocumentLocale,
            OssThresholdExceeded = OssThresholdExceeded,
            MailOrderThresholdExceeded = ChMailOrderThresholdExceeded,
            ConsignmentValueEur = ConsignmentValueEur,
            ConsignmentTaxChf = ConsignmentTaxChf,
            AllocationMethod = string.IsNullOrEmpty(AllocationMethod) ? TaxAllocationMethods.DayCount : AllocationMethod,
        };
    }
}
