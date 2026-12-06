// <copyright file="CatalogMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Categories;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Catalog.Units;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Catalog;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class CatalogMappingProfileTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void Configuration_IsValid() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CatalogMappingProfile>(), NullLoggerFactory.Instance).AssertConfigurationIsValid();

    [Fact]
    public void Map_Brand_CopiesTheFields()
    {
        var tenant = Guid.NewGuid();
        var brand = new ProductBrand("Acme");
        brand.AssignTenant(tenant);

        var dto = CreateMapper().Map<ProductBrandDto>(brand);

        Assert.Equal(brand.Id, dto.Id);
        Assert.Equal(tenant, dto.TenantId);
        Assert.Equal("Acme", dto.Name);
    }

    [Fact]
    public void Map_Category_CopiesTheParent()
    {
        var parent = Guid.NewGuid();
        var category = new ProductCategory("Tools");
        category.MoveUnder(parent);

        var dto = CreateMapper().Map<ProductCategoryDto>(category);

        Assert.Equal(parent, dto.ParentId);
        Assert.Equal("Tools", dto.Name);
    }

    [Fact]
    public void Map_Unit_CopiesTheFields()
    {
        var dto = CreateMapper().Map<UnitOfMeasureDto>(new UnitOfMeasure("kg", "Kilogram"));

        Assert.Equal("kg", dto.Code);
        Assert.Equal("Kilogram", dto.Name);
    }

    [Fact]
    public void Map_PaymentTerm_LeavesTheInstallmentsEmpty()
    {
        var term = new PaymentTerm("30", "Thirty");
        term.SetDiscount(2m, 10);
        term.SetEndOfMonth(true);
        term.SetSdiTermsCode("TP02");

        var dto = CreateMapper().Map<PaymentTermDto>(term);

        Assert.Equal(("30", "Thirty", 30, true), (dto.Code, dto.Name, dto.Days, dto.EndOfMonth));
        Assert.Equal(2m, dto.DiscountPercent);
        Assert.Equal(10, dto.DiscountDays);
        Assert.Equal("TP02", dto.SdiTermsCode);
        Assert.Empty(dto.Installments);
    }

    [Fact]
    public void Map_Installment_CopiesTheFields()
    {
        var termId = Guid.NewGuid();

        var dto = CreateMapper().Map<PaymentTermInstallmentDto>(new PaymentTermInstallment(termId, null, 2, 40m, 60));

        Assert.Equal((termId, 2, 40m, 60), (dto.PaymentTermId, dto.Sequence, dto.Percent, dto.Days));
    }

    [Fact]
    public void Map_PriceList_ConvertsDatesAndLeavesTheItemsUnset()
    {
        var list = new PriceList("Retail", "CHF");
        list.SetValidity(Day, Day.AddDays(1));
        list.SetParent(Guid.NewGuid(), 5m);
        list.SetCode("RT");
        list.SetChannel("B2B");
        list.SetRoundingMode("SWISS_005");
        list.SetPriority(4);

        var dto = CreateMapper().Map<PriceListDto>(list);

        Assert.Equal(new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc), dto.ValidFrom);
        Assert.Equal(DateTimeKind.Utc, dto.ValidFrom!.Value.Kind);
        Assert.Equal(new DateTime(2026, 6, 16, 0, 0, 0, DateTimeKind.Utc), dto.ValidTo);
        Assert.Equal(("RT", "B2B", "SWISS_005", 4), (dto.Code, dto.Channel, dto.RoundingMode, dto.Priority));
        Assert.Equal(5m, dto.PriceAdjustmentPercent);
        Assert.Null(dto.Items);
    }

    [Fact]
    public void Map_PriceListWithoutDates_KeepsThemNull()
    {
        var dto = CreateMapper().Map<PriceListDto>(new PriceList("Retail", "EUR"));

        Assert.Null(dto.ValidFrom);
        Assert.Null(dto.ValidTo);
    }

    [Fact]
    public void Map_PriceListItem_ConvertsDates()
    {
        var item = new PriceListItem(Guid.NewGuid(), null, Guid.NewGuid(), 9m);
        item.SetQuantityRange(2m, 5m);
        item.SetDiscount("10", "ADDITIVE");
        item.SetValidity(Day, null);

        var dto = CreateMapper().Map<PriceListItemDto>(item);

        Assert.Equal(new DateTime(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc), dto.ValidFrom);
        Assert.Null(dto.ValidTo);
        Assert.Equal((9m, 2m, 5m), (dto.Price, dto.MinQuantity, dto.MaxQuantity));
        Assert.Equal(("10", "ADDITIVE"), (dto.DiscountCascade, dto.DiscountMode));
    }

    [Fact]
    public void Map_CustomsTaricCode_CopiesTheFieldsIncludingDescriptionsAndMeasures()
    {
        var code = new CustomsTaricCode("12345678");
        code.Describe(new Dictionary<string, string?> { ["en"] = "Horses" });
        code.SetValidity(Day, Day);
        code.SetDutyRatePercent(2m);
        code.SetMeasures([new TaricMeasure("DUTY")]);

        var dto = CreateMapper().Map<CustomsTaricCodeDto>(code);

        Assert.Equal(("12345678", "CN8", "12"), (dto.Code, dto.Level, dto.Chapter));
        Assert.Equal("Horses", dto.Description["en"]);
        Assert.Equal(Day, dto.ValidFrom);
        Assert.Equal(2m, dto.DutyRatePercent);
        Assert.Equal("DUTY", Assert.Single(dto.Measures).Type);
    }

    [Fact]
    public void Map_FreeTradeAgreement_CopiesTheCollections()
    {
        var agreement = new FreeTradeAgreement("EU-CH");
        agreement.Rename(new Dictionary<string, string?> { ["en"] = "EU Switzerland" });
        agreement.SetPartnerCountries(["IT", "CH"]);
        agreement.SetProofTypes(["EUR.1"]);
        agreement.SetExporterSupport(true, false);

        var dto = CreateMapper().Map<FreeTradeAgreementDto>(agreement);

        Assert.Equal("EU Switzerland", dto.Name["en"]);
        Assert.Equal(["IT", "CH"], dto.PartnerCountries);
        Assert.Equal(["EUR.1"], dto.ProofTypes);
        Assert.True(dto.SupportsApprovedExporter);
        Assert.False(dto.SupportsRex);
    }

    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<CatalogMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
}
