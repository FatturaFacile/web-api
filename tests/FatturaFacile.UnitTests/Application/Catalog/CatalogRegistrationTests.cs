// <copyright file="CatalogRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog;
using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Categories;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Catalog.Units;
using FatturaFacile.Domain.Catalog;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Catalog;

public sealed class CatalogRegistrationTests
{
    [Fact]
    public void AddCatalog_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => CatalogRegistration.AddCatalog(null!));

    [Fact]
    public void AddCatalog_ReturnsTheSameCollection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddCatalog());
    }

    [Fact]
    public void AddCatalog_RegistersTheLoopGuardAsScoped()
    {
        var services = new ServiceCollection().AddCatalog();

        var descriptor = Assert.Single(services, d => d.ServiceType == typeof(PriceListLoopGuard));
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    [Theory]
    [InlineData(typeof(IRequestHandler<GetCatalogItemQuery<ProductBrand, ProductBrandDto>, ProductBrandDto>), typeof(GetCatalogItemQueryHandler<ProductBrand, ProductBrandDto>))]
    [InlineData(typeof(IRequestHandler<DeleteCatalogItemCommand<ProductBrand>, bool>), typeof(DeleteCatalogItemCommandHandler<ProductBrand>))]
    [InlineData(typeof(IRequestHandler<ListCatalogItemsQuery<ProductBrand, ProductBrandDto>, IReadOnlyList<ProductBrandDto>>), typeof(ListCatalogItemsQueryHandler<ProductBrand, ProductBrandDto>))]
    [InlineData(typeof(IRequestHandler<GetCatalogItemQuery<ProductCategory, ProductCategoryDto>, ProductCategoryDto>), typeof(GetCatalogItemQueryHandler<ProductCategory, ProductCategoryDto>))]
    [InlineData(typeof(IRequestHandler<DeleteCatalogItemCommand<ProductCategory>, bool>), typeof(DeleteCatalogItemCommandHandler<ProductCategory>))]
    [InlineData(typeof(IRequestHandler<ListCatalogItemsQuery<ProductCategory, ProductCategoryDto>, IReadOnlyList<ProductCategoryDto>>), typeof(ListCatalogItemsQueryHandler<ProductCategory, ProductCategoryDto>))]
    [InlineData(typeof(IRequestHandler<GetCatalogItemQuery<UnitOfMeasure, UnitOfMeasureDto>, UnitOfMeasureDto>), typeof(GetCatalogItemQueryHandler<UnitOfMeasure, UnitOfMeasureDto>))]
    [InlineData(typeof(IRequestHandler<DeleteCatalogItemCommand<UnitOfMeasure>, bool>), typeof(DeleteCatalogItemCommandHandler<UnitOfMeasure>))]
    [InlineData(typeof(IRequestHandler<ListCatalogItemsQuery<UnitOfMeasure, UnitOfMeasureDto>, IReadOnlyList<UnitOfMeasureDto>>), typeof(ListCatalogItemsQueryHandler<UnitOfMeasure, UnitOfMeasureDto>))]
    [InlineData(typeof(IRequestHandler<GetCatalogItemQuery<CustomsTaricCode, CustomsTaricCodeDto>, CustomsTaricCodeDto>), typeof(GetCatalogItemQueryHandler<CustomsTaricCode, CustomsTaricCodeDto>))]
    [InlineData(typeof(IRequestHandler<DeleteCatalogItemCommand<CustomsTaricCode>, bool>), typeof(DeleteCatalogItemCommandHandler<CustomsTaricCode>))]
    [InlineData(typeof(IRequestHandler<GetCatalogItemQuery<FreeTradeAgreement, FreeTradeAgreementDto>, FreeTradeAgreementDto>), typeof(GetCatalogItemQueryHandler<FreeTradeAgreement, FreeTradeAgreementDto>))]
    [InlineData(typeof(IRequestHandler<DeleteCatalogItemCommand<FreeTradeAgreement>, bool>), typeof(DeleteCatalogItemCommandHandler<FreeTradeAgreement>))]
    public void AddCatalog_ClosesTheGenericHandlers(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection().AddCatalog();

        var descriptor = Assert.Single(services, d => d.ServiceType == serviceType);
        Assert.Equal(implementationType, descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Transient, descriptor.Lifetime);
    }

    [Fact]
    public void AddCatalog_DoesNotRegisterListHandlersForTheGridResources()
    {
        var services = new ServiceCollection().AddCatalog();

        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IRequestHandler<ListCatalogItemsQuery<CustomsTaricCode, CustomsTaricCodeDto>, IReadOnlyList<CustomsTaricCodeDto>>));
        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IRequestHandler<ListCatalogItemsQuery<FreeTradeAgreement, FreeTradeAgreementDto>, IReadOnlyList<FreeTradeAgreementDto>>));
    }
}
