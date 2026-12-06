// <copyright file="DropshipVatSchemeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The VAT treatment of a dropshipment from the country of the buyer (our company), of the supplier and of the customer or
/// delivery (Laravel "DropshipVatSchemeResolver"). It knows Italy, Switzerland and the other EU member states; any other
/// country is a third country. The goods move from the supplier straight to the delivery country.
/// </summary>
public static class DropshipVatSchemeResolver
{
    private const string KeyPrefix = "procurement.dropship.vat.annotation.";
    private const string Italy = "IT";
    private const string Switzerland = "CH";
    private const string Arrivals = "arrivals";
    private const string Dispatches = "dispatches";

    private static readonly FrozenSet<string> EuMemberStates = new[]
    {
        "AT", "BE", "BG", "CY", "CZ", "DE", "DK", "EE", "ES", "FI", "FR", "GR", "HR", "HU", "IE", "IT", "LT", "LU", "LV", "MT", "NL", "PL", "PT", "RO", "SE", "SI", "SK",
    }.ToFrozenSet(StringComparer.Ordinal);

    private static readonly string[] ReverseChargeSaleSchemes =
        [DropshipVatSchemes.IntraEuSupply, DropshipVatSchemes.NationalTriangulation, DropshipVatSchemes.EuTriangulation];

    private static readonly string[] ZeroRatedSchemes =
        [DropshipVatSchemes.Export, DropshipVatSchemes.NationalTriangulation, DropshipVatSchemes.IntraEuSupply, DropshipVatSchemes.EuTriangulation];

    /// <summary>
    /// Determines whether a country is an EU member state.
    /// </summary>
    /// <param name="country">The ISO country code (case is ignored).</param>
    /// <returns><see langword="true"/> for a member state.</returns>
    public static bool IsEuMemberState(string country) => EuMemberStates.Contains(Normalize(country));

    /// <summary>
    /// Determines the scheme from the countries and the flags that go with it.
    /// </summary>
    /// <param name="buyerCountry">The country of our company.</param>
    /// <param name="supplierCountry">The country of the supplier.</param>
    /// <param name="customerCountry">The country of the customer.</param>
    /// <param name="deliveryCountry">Where the supplier delivers; defaults to the country of the customer.</param>
    /// <returns>The resolution.</returns>
    public static DropshipVatResolution Resolve(string buyerCountry, string supplierCountry, string customerCountry, string? deliveryCountry = null)
    {
        var buyer = Normalize(buyerCountry);
        var supplier = Normalize(supplierCountry);
        var customer = Normalize(customerCountry);
        var delivery = Normalize(deliveryCountry);
        delivery = delivery.Length > 0 ? delivery : customer;
        return ForScheme(SchemeOf(buyer, supplier, delivery), buyer, supplier, customer, delivery);
    }

    /// <summary>
    /// Builds the flags, annotations and Intrastat obligation that go with a scheme for the given countries (used by the
    /// resolution and by a manual override).
    /// </summary>
    /// <param name="scheme">The scheme.</param>
    /// <param name="buyerCountry">The country of our company.</param>
    /// <param name="supplierCountry">The country of the supplier.</param>
    /// <param name="customerCountry">The country of the customer.</param>
    /// <param name="deliveryCountry">The country the supplier delivers to.</param>
    /// <returns>The resolution.</returns>
    public static DropshipVatResolution ForScheme(string scheme, string buyerCountry, string supplierCountry, string customerCountry, string deliveryCountry)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        var buyer = Normalize(buyerCountry);
        var supplier = Normalize(supplierCountry);
        var customer = Normalize(customerCountry);
        var delivery = Normalize(deliveryCountry);
        var flow = IntrastatFlowOf(scheme, buyer);
        return new DropshipVatResolution(
            scheme,
            buyer,
            supplier,
            customer,
            delivery,
            Same(scheme, DropshipVatSchemes.IntraEuAcquisition),
            ReverseChargeSaleSchemes.Contains(scheme, StringComparer.Ordinal),
            Same(scheme, DropshipVatSchemes.Import),
            ZeroRatedSchemes.Contains(scheme, StringComparer.Ordinal),
            RequiresForeignRegistration(scheme, buyer, delivery),
            flow is not null,
            flow,
            AnnotationKeys(scheme, buyer),
            LegalReference(scheme, buyer),
            !Same(customer, delivery));
    }

    private static bool Same(string left, string right) => string.Equals(left, right, StringComparison.Ordinal);

    private static string Normalize(string? country) => (country ?? string.Empty).Trim().ToUpperInvariant();

    private static T ByBuyer<T>(string buyer, T italian, T swiss, T other) => buyer switch
    {
        Italy => italian,
        Switzerland => swiss,
        _ => other,
    };

    private static bool RequiresForeignRegistration(string scheme, string buyer, string delivery)
    {
        var foreignImport = !Same(delivery, buyer) && IsEuMemberState(delivery) && IsEuMemberState(buyer);
        return Same(scheme, DropshipVatSchemes.ForeignDomestic) || (Same(scheme, DropshipVatSchemes.Import) && foreignImport);
    }

    private static string? IntrastatFlowOf(string scheme, string buyer) => IsEuMemberState(buyer)
        ? scheme switch
        {
            DropshipVatSchemes.IntraEuAcquisition => Arrivals,
            DropshipVatSchemes.IntraEuSupply or DropshipVatSchemes.NationalTriangulation or DropshipVatSchemes.EuTriangulation => Dispatches,
            _ => null,
        }
        : null;

    private static string[] AnnotationNames(string scheme, string buyer) => scheme switch
    {
        DropshipVatSchemes.NationalTriangulation => ["art_58_c1_dl_331_93", "art_41_dl_331_93"],
        DropshipVatSchemes.EuTriangulation => [ByBuyer(buyer, "triangular_art_58_c2_dl_331_93", swiss: "triangular_art_141_dir", other: "triangular_art_141_dir"), "customer_liable_art_141_dir"],
        DropshipVatSchemes.IntraEuAcquisition => [ByBuyer(buyer, "reverse_charge_art_46_dl_331_93", swiss: "reverse_charge_art_196_dir", other: "reverse_charge_art_196_dir")],
        DropshipVatSchemes.IntraEuSupply => [ByBuyer(buyer, "intra_eu_supply_art_41_dl_331_93", swiss: "intra_eu_supply_art_138_dir", other: "intra_eu_supply_art_138_dir")],
        DropshipVatSchemes.Import => [ByBuyer(buyer, "import_art_67_dpr_633_72", swiss: "import_art_52_mwstg", other: "import_art_201_dir")],
        DropshipVatSchemes.Export => [ByBuyer(buyer, "export_art_8_dpr_633_72", swiss: "export_art_23_mwstg", other: "export_art_146_dir")],
        DropshipVatSchemes.OutOfScope => [ByBuyer(buyer, "out_of_scope_art_7_bis_dpr_633_72", swiss: "out_of_scope_art_1_mwstg", other: "out_of_scope_territory")],
        _ => [],
    };

    private static List<string> AnnotationKeys(string scheme, string buyer) =>
        [.. AnnotationNames(scheme, buyer).Select(name => KeyPrefix + name)];

    private static string? LegalReference(string scheme, string buyer) => scheme switch
    {
        DropshipVatSchemes.NationalTriangulation => "art. 58 c.1 DL 331/93",
        DropshipVatSchemes.EuTriangulation => ByBuyer<string?>(buyer, "art. 58 c.2 DL 331/93", swiss: "art. 141 Dir. 2006/112/EC", other: "art. 141 Dir. 2006/112/EC"),
        DropshipVatSchemes.IntraEuAcquisition => ByBuyer<string?>(buyer, "art. 46 DL 331/93", swiss: "art. 20 Dir. 2006/112/EC", other: "art. 20 Dir. 2006/112/EC"),
        DropshipVatSchemes.IntraEuSupply => ByBuyer<string?>(buyer, "art. 41 DL 331/93", swiss: "art. 138 Dir. 2006/112/EC", other: "art. 138 Dir. 2006/112/EC"),
        DropshipVatSchemes.Import => ByBuyer<string?>(buyer, "art. 67 DPR 633/72", swiss: "art. 52 MWSTG", other: "art. 201 Dir. 2006/112/EC"),
        DropshipVatSchemes.Export => ByBuyer<string?>(buyer, "art. 8 DPR 633/72", swiss: "art. 23 MWSTG", other: "art. 146 Dir. 2006/112/EC"),
        DropshipVatSchemes.OutOfScope => ByBuyer<string?>(buyer, "art. 7-bis DPR 633/72", swiss: "art. 1 MWSTG", other: null),
        _ => null,
    };

    private static string SchemeOf(string buyer, string supplier, string delivery) =>
        (IsEuMemberState(buyer), Same(supplier, buyer), IsEuMemberState(supplier), IsEuMemberState(delivery)) switch
        {
            (false, _, _, _) => ThirdCountryBuyerScheme(buyer, supplier, delivery),
            (true, true, _, _) => DomesticSupplierScheme(buyer, delivery),
            (true, false, true, _) => EuSupplierScheme(buyer, supplier, delivery),
            (true, false, false, true) => DropshipVatSchemes.Import,
            _ => DropshipVatSchemes.OutOfScope,
        };

    private static string ThirdCountryBuyerScheme(string buyer, string supplier, string delivery) =>
        (Same(supplier, buyer), Same(delivery, buyer)) switch
        {
            (true, true) => DropshipVatSchemes.Domestic,
            (false, true) => DropshipVatSchemes.Import,
            (true, false) => DropshipVatSchemes.Export,
            _ => DropshipVatSchemes.OutOfScope,
        };

    private static string DomesticSupplierScheme(string buyer, string delivery) =>
        (Same(delivery, buyer), IsEuMemberState(delivery)) switch
        {
            (true, _) => DropshipVatSchemes.Domestic,
            (false, true) => Same(buyer, Italy) ? DropshipVatSchemes.NationalTriangulation : DropshipVatSchemes.IntraEuSupply,
            _ => DropshipVatSchemes.Export,
        };

    private static string EuSupplierScheme(string buyer, string supplier, string delivery) =>
        (Same(delivery, buyer), Same(delivery, supplier), IsEuMemberState(delivery)) switch
        {
            (true, _, _) => DropshipVatSchemes.IntraEuAcquisition,
            (false, true, _) => DropshipVatSchemes.ForeignDomestic,
            (false, false, true) => DropshipVatSchemes.EuTriangulation,
            _ => DropshipVatSchemes.Export,
        };
}
