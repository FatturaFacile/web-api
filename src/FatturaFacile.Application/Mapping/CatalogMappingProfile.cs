// <copyright file="CatalogMappingProfile.cs" company="Fattura Facile">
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
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the catalog features. The child collections of the payment terms and the price lists are
/// filled by their projection helpers, so the entity mappings leave them empty.
/// </summary>
public sealed class CatalogMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogMappingProfile"/> class.
    /// </summary>
    public CatalogMappingProfile()
    {
        AllowNullCollections = true;
        CreateMap<DateOnly, DateTime>().ConvertUsing(date => date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

        _ = CreateMap<ProductBrand, ProductBrandDto>();
        _ = CreateMap<ProductCategory, ProductCategoryDto>();
        _ = CreateMap<UnitOfMeasure, UnitOfMeasureDto>();
        _ = CreateMap<PaymentTermInstallment, PaymentTermInstallmentDto>();
        _ = CreateMap<PaymentTerm, PaymentTermDto>()
            .ForCtorParam(nameof(PaymentTermDto.Installments), options => options.MapFrom(_ => new List<PaymentTermInstallmentDto>()));
        _ = CreateMap<PriceListItem, PriceListItemDto>();
        _ = CreateMap<PriceList, PriceListDto>()
            .ForCtorParam(nameof(PriceListDto.Items), options => options.MapFrom(_ => (IReadOnlyList<PriceListItemDto>?)null));
        _ = CreateMap<CustomsTaricCode, CustomsTaricCodeDto>();
        _ = CreateMap<FreeTradeAgreement, FreeTradeAgreementDto>();
    }
}
