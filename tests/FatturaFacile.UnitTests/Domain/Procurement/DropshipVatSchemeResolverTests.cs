// <copyright file="DropshipVatSchemeResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class DropshipVatSchemeResolverTests
{
    private const string Key = "procurement.dropship.vat.annotation.";

    [Theory]
    [InlineData("CH", "CH", "CH", DropshipVatSchemes.Domestic)]
    [InlineData("CH", "DE", "CH", DropshipVatSchemes.Import)]
    [InlineData("CH", "CH", "DE", DropshipVatSchemes.Export)]
    [InlineData("CH", "DE", "FR", DropshipVatSchemes.OutOfScope)]
    [InlineData("IT", "IT", "IT", DropshipVatSchemes.Domestic)]
    [InlineData("IT", "IT", "DE", DropshipVatSchemes.NationalTriangulation)]
    [InlineData("IT", "IT", "US", DropshipVatSchemes.Export)]
    [InlineData("DE", "DE", "FR", DropshipVatSchemes.IntraEuSupply)]
    [InlineData("IT", "DE", "IT", DropshipVatSchemes.IntraEuAcquisition)]
    [InlineData("IT", "DE", "DE", DropshipVatSchemes.ForeignDomestic)]
    [InlineData("IT", "DE", "FR", DropshipVatSchemes.EuTriangulation)]
    [InlineData("IT", "DE", "US", DropshipVatSchemes.Export)]
    [InlineData("IT", "US", "FR", DropshipVatSchemes.Import)]
    [InlineData("IT", "US", "US", DropshipVatSchemes.OutOfScope)]
    public void Resolve_PicksTheSchemeOfTheCountries(string buyer, string supplier, string delivery, string expected)
    {
        var resolution = DropshipVatSchemeResolver.Resolve(buyer, supplier, delivery, delivery);

        Assert.Equal(expected, resolution.Scheme);
        Assert.Equal((buyer, supplier, delivery, delivery), (resolution.BuyerCountry, resolution.SupplierCountry, resolution.CustomerCountry, resolution.DeliveryCountry));
    }

    [Fact]
    public void Resolve_NormalizesTheCountriesAndDefaultsTheDeliveryToTheCustomer()
    {
        var resolution = DropshipVatSchemeResolver.Resolve(" it ", "de", " fr ");

        Assert.Equal(("IT", "DE", "FR", "FR", DropshipVatSchemes.EuTriangulation), (resolution.BuyerCountry, resolution.SupplierCountry, resolution.CustomerCountry, resolution.DeliveryCountry, resolution.Scheme));
        Assert.False(resolution.CustomerCountryMismatch);
    }

    [Fact]
    public void Resolve_FlagsACustomerThatIsNotWhereTheGoodsGo()
    {
        var resolution = DropshipVatSchemeResolver.Resolve("IT", "IT", "FR", "DE");

        Assert.True(resolution.CustomerCountryMismatch);
        Assert.Equal("DE", resolution.DeliveryCountry);
    }

    [Fact]
    public void Resolve_AnItalianDomesticSupplyHasNoFlags()
    {
        var resolution = DropshipVatSchemeResolver.Resolve("IT", "IT", "IT", "IT");

        Assert.Equal((false, false, false, false, false, false), (resolution.ReverseChargePurchase, resolution.ReverseChargeSale, resolution.ImportVat, resolution.ZeroRatedSale, resolution.RequiresForeignRegistration, resolution.IntrastatRequired));
        Assert.Null(resolution.IntrastatFlow);
        Assert.Empty(resolution.AnnotationKeys);
        Assert.Null(resolution.LegalReference);
    }

    [Fact]
    public void Resolve_AnIntraEuAcquisitionIsAReverseChargePurchaseDeclaredAsArrival()
    {
        var resolution = DropshipVatSchemeResolver.Resolve("IT", "DE", "IT", "IT");

        Assert.Equal((true, false, false, false, true, "arrivals"), (resolution.ReverseChargePurchase, resolution.ReverseChargeSale, resolution.ZeroRatedSale, resolution.RequiresForeignRegistration, resolution.IntrastatRequired, resolution.IntrastatFlow));
        Assert.Equal([Key + "reverse_charge_art_46_dl_331_93"], resolution.AnnotationKeys);
        Assert.Equal("art. 46 DL 331/93", resolution.LegalReference);
    }

    [Fact]
    public void Resolve_ANationalTriangulationIsAZeroRatedReverseChargeSaleDeclaredAsDispatch()
    {
        var resolution = DropshipVatSchemeResolver.Resolve("IT", "IT", "DE", "DE");

        Assert.Equal((false, true, true, true, "dispatches"), (resolution.ReverseChargePurchase, resolution.ReverseChargeSale, resolution.ZeroRatedSale, resolution.IntrastatRequired, resolution.IntrastatFlow));
        Assert.Equal([Key + "art_58_c1_dl_331_93", Key + "art_41_dl_331_93"], resolution.AnnotationKeys);
        Assert.Equal("art. 58 c.1 DL 331/93", resolution.LegalReference);
    }

    [Fact]
    public void Resolve_AnImportDeliveredToAnotherMemberStateNeedsAForeignRegistration()
    {
        var foreign = DropshipVatSchemeResolver.Resolve("IT", "US", "FR", "FR");
        var home = DropshipVatSchemeResolver.Resolve("IT", "US", "IT", "IT");

        Assert.True(foreign.ImportVat);
        Assert.True(foreign.RequiresForeignRegistration);
        Assert.True(home.ImportVat);
        Assert.False(home.RequiresForeignRegistration);
        Assert.Equal([Key + "import_art_67_dpr_633_72"], home.AnnotationKeys);
        Assert.Equal("art. 67 DPR 633/72", home.LegalReference);
    }

    [Fact]
    public void Resolve_AForeignDomesticSupplyNeedsAForeignRegistration()
    {
        var resolution = DropshipVatSchemeResolver.Resolve("IT", "DE", "DE", "DE");

        Assert.Equal(DropshipVatSchemes.ForeignDomestic, resolution.Scheme);
        Assert.True(resolution.RequiresForeignRegistration);
        Assert.Empty(resolution.AnnotationKeys);
        Assert.Null(resolution.LegalReference);
    }

    [Fact]
    public void Resolve_ASwissBuyerHasNoIntrastatAndSwissReferences()
    {
        var import = DropshipVatSchemeResolver.Resolve("CH", "DE", "CH", "CH");
        var export = DropshipVatSchemeResolver.Resolve("CH", "CH", "DE", "DE");
        var outside = DropshipVatSchemeResolver.Resolve("CH", "DE", "FR", "FR");

        Assert.All(new[] { import, export, outside }, r => Assert.False(r.IntrastatRequired));
        Assert.Equal([Key + "import_art_52_mwstg"], import.AnnotationKeys);
        Assert.Equal("art. 52 MWSTG", import.LegalReference);
        Assert.Equal([Key + "export_art_23_mwstg"], export.AnnotationKeys);
        Assert.Equal("art. 23 MWSTG", export.LegalReference);
        Assert.Equal([Key + "out_of_scope_art_1_mwstg"], outside.AnnotationKeys);
        Assert.Equal("art. 1 MWSTG", outside.LegalReference);
        Assert.False(import.RequiresForeignRegistration);
    }

    [Fact]
    public void ForScheme_UsesTheGenericDirectiveReferencesOutsideItalyAndSwitzerland()
    {
        var triangulation = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.EuTriangulation, "DE", "FR", "ES", "ES");
        var acquisition = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.IntraEuAcquisition, "DE", "FR", "DE", "DE");
        var supply = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.IntraEuSupply, "DE", "DE", "FR", "FR");
        var import = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.Import, "DE", "US", "DE", "DE");
        var export = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.Export, "DE", "DE", "US", "US");
        var outside = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.OutOfScope, "DE", "US", "US", "US");

        Assert.Equal([Key + "triangular_art_141_dir", Key + "customer_liable_art_141_dir"], triangulation.AnnotationKeys);
        Assert.Equal("art. 141 Dir. 2006/112/EC", triangulation.LegalReference);
        Assert.Equal([Key + "reverse_charge_art_196_dir"], acquisition.AnnotationKeys);
        Assert.Equal("art. 20 Dir. 2006/112/EC", acquisition.LegalReference);
        Assert.Equal([Key + "intra_eu_supply_art_138_dir"], supply.AnnotationKeys);
        Assert.Equal("art. 138 Dir. 2006/112/EC", supply.LegalReference);
        Assert.Equal([Key + "import_art_201_dir"], import.AnnotationKeys);
        Assert.Equal("art. 201 Dir. 2006/112/EC", import.LegalReference);
        Assert.Equal([Key + "export_art_146_dir"], export.AnnotationKeys);
        Assert.Equal("art. 146 Dir. 2006/112/EC", export.LegalReference);
        Assert.Equal([Key + "out_of_scope_territory"], outside.AnnotationKeys);
        Assert.Null(outside.LegalReference);
    }

    [Fact]
    public void ForScheme_UsesTheItalianReferencesForEveryTaxedScheme()
    {
        var triangulation = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.EuTriangulation, "IT", "DE", "FR", "FR");
        var supply = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.IntraEuSupply, "IT", "IT", "FR", "FR");
        var export = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.Export, "IT", "IT", "US", "US");
        var outside = DropshipVatSchemeResolver.ForScheme(DropshipVatSchemes.OutOfScope, "IT", "US", "US", "US");

        Assert.Equal([Key + "triangular_art_58_c2_dl_331_93", Key + "customer_liable_art_141_dir"], triangulation.AnnotationKeys);
        Assert.Equal("art. 58 c.2 DL 331/93", triangulation.LegalReference);
        Assert.Equal([Key + "intra_eu_supply_art_41_dl_331_93"], supply.AnnotationKeys);
        Assert.Equal("art. 41 DL 331/93", supply.LegalReference);
        Assert.Equal([Key + "export_art_8_dpr_633_72"], export.AnnotationKeys);
        Assert.Equal("art. 8 DPR 633/72", export.LegalReference);
        Assert.Equal([Key + "out_of_scope_art_7_bis_dpr_633_72"], outside.AnnotationKeys);
        Assert.Equal("art. 7-bis DPR 633/72", outside.LegalReference);
    }

    [Fact]
    public void ForScheme_AnUnknownSchemeCarriesNoFlagsAndNoReferences()
    {
        var resolution = DropshipVatSchemeResolver.ForScheme("mystery", "IT", "IT", "IT", "IT");

        Assert.Equal("mystery", resolution.Scheme);
        Assert.Empty(resolution.AnnotationKeys);
        Assert.Null(resolution.LegalReference);
        Assert.Null(resolution.IntrastatFlow);
    }

    [Fact]
    public void ForScheme_RefusesAMissingScheme() =>
        Assert.Throws<ArgumentNullException>(() => DropshipVatSchemeResolver.ForScheme(null!, "IT", "IT", "IT", "IT"));

    [Theory]
    [InlineData("IT", true)]
    [InlineData("it", true)]
    [InlineData(" de ", true)]
    [InlineData("CH", false)]
    [InlineData("US", false)]
    [InlineData("", false)]
    public void IsEuMemberState_KnowsTheMemberStates(string country, bool expected) =>
        Assert.Equal(expected, DropshipVatSchemeResolver.IsEuMemberState(country));

    [Fact]
    public void Schemes_ListsEverySchemeOnce()
    {
        Assert.Equal(9, DropshipVatSchemes.All.Count);
        Assert.Equal(DropshipVatSchemes.All.Count, DropshipVatSchemes.All.Distinct(StringComparer.Ordinal).Count());
    }
}
