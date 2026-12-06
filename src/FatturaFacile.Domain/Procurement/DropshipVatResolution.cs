// <copyright file="DropshipVatResolution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The VAT treatment of a dropshipment: the scheme, the countries it was derived from and the flags that go with it.
/// </summary>
/// <param name="Scheme">The scheme (see <see cref="DropshipVatSchemes"/>).</param>
/// <param name="BuyerCountry">The country of our company.</param>
/// <param name="SupplierCountry">The country of the supplier.</param>
/// <param name="CustomerCountry">The country of the customer.</param>
/// <param name="DeliveryCountry">The country the supplier delivers to.</param>
/// <param name="ReverseChargePurchase">Whether the purchase is under reverse charge.</param>
/// <param name="ReverseChargeSale">Whether the sale is under reverse charge.</param>
/// <param name="ImportVat">Whether import VAT is due.</param>
/// <param name="ZeroRatedSale">Whether the sale is zero rated.</param>
/// <param name="RequiresForeignRegistration">Whether a foreign VAT registration is required.</param>
/// <param name="IntrastatRequired">Whether an Intrastat declaration is required.</param>
/// <param name="IntrastatFlow">The Intrastat flow ("arrivals" or "dispatches"), or <see langword="null"/>.</param>
/// <param name="AnnotationKeys">The translation keys of the invoice annotations.</param>
/// <param name="LegalReference">The legal reference, or <see langword="null"/>.</param>
/// <param name="CustomerCountryMismatch">Whether the customer country differs from the delivery country.</param>
public sealed record DropshipVatResolution(
    string Scheme,
    string BuyerCountry,
    string SupplierCountry,
    string CustomerCountry,
    string DeliveryCountry,
    bool ReverseChargePurchase,
    bool ReverseChargeSale,
    bool ImportVat,
    bool ZeroRatedSale,
    bool RequiresForeignRegistration,
    bool IntrastatRequired,
    string? IntrastatFlow,
    IReadOnlyList<string> AnnotationKeys,
    string? LegalReference,
    bool CustomerCountryMismatch);
