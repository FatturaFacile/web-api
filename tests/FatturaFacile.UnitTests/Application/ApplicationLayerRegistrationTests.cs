// <copyright file="ApplicationLayerRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.Internal;
using FatturaFacile.Application;
using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Catalog;
using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Platform.Branches;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Application.Platform.Session;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Application.Translations;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

public sealed class ApplicationLayerRegistrationTests
{
    [Fact]
    public void AddApplication_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationLayerRegistration.AddApplication(null!));

    [Fact]
    public void AddApplication_ReturnsSameCollection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddApplication());
    }

    [Fact]
    public void AddApplication_InvokesConfigureCallback()
    {
        ApplicationOptions? captured = null;

        new ServiceCollection().AddApplication(o =>
        {
            o.MediatRLicenseKey = "mediatr-key";
            o.AutoMapperLicenseKey = "automapper-key";
            captured = o;
        });

        Assert.NotNull(captured);
        Assert.Equal("mediatr-key", captured.MediatRLicenseKey);
        Assert.Equal("automapper-key", captured.AutoMapperLicenseKey);
    }

    [Theory]
    [InlineData(typeof(IRequestHandler<GetCompanyQuery, CompanyDto>), typeof(GetCompanyQueryHandler))]
    [InlineData(typeof(IRequestHandler<CreateCompanyCommand, CompanyDto>), typeof(CreateCompanyCommandHandler))]
    [InlineData(typeof(IRequestHandler<ListCompaniesQuery, GridResult<CompanyDto>>), typeof(ListCompaniesQueryHandler))]
    [InlineData(typeof(IRequestHandler<ListBranchesQuery, GridResult<BranchDto>>), typeof(ListBranchesQueryHandler))]
    [InlineData(typeof(IRequestHandler<GetProfileQuery, ProfileDto>), typeof(GetProfileQueryHandler))]
    [InlineData(typeof(IRequestHandler<SwitchTenantCommand, SwitchTenantResult?>), typeof(SwitchTenantCommandHandler))]
    [InlineData(typeof(IRequestHandler<GetTranslationsQuery, TranslationBundleDto>), typeof(GetTranslationsQueryHandler))]
    [InlineData(typeof(IValidator<CreateCompanyCommand>), typeof(CreateCompanyCommandValidator))]
    [InlineData(typeof(IValidator<GetTranslationsQuery>), typeof(GetTranslationsQueryValidator))]
    [InlineData(typeof(IGridQuery), typeof(GridQuery))]
    [InlineData(typeof(IRequestHandler<SavePriceListCommand, PriceListDto>), typeof(SavePriceListCommandHandler))]
    [InlineData(typeof(IRequestHandler<GetPaymentScheduleQuery, PaymentScheduleDto>), typeof(GetPaymentScheduleQueryHandler))]
    [InlineData(typeof(IValidator<SavePriceListCommand>), typeof(SavePriceListCommandValidator))]
    [InlineData(typeof(IRequestHandler<GetCatalogItemQuery<ProductBrand, ProductBrandDto>, ProductBrandDto>), typeof(GetCatalogItemQueryHandler<ProductBrand, ProductBrandDto>))]
    [InlineData(typeof(PriceListLoopGuard), typeof(PriceListLoopGuard))]
    [InlineData(typeof(IRequestHandler<SaveQuoteCommand, QuoteDto>), typeof(SaveQuoteCommandHandler))]
    [InlineData(typeof(IValidator<SaveQuoteCommand>), typeof(SaveQuoteCommandValidator))]
    [InlineData(typeof(ITenantCalendar), typeof(TenantCalendar))]
    [InlineData(typeof(QuoteLineStore), typeof(QuoteLineStore))]
    [InlineData(typeof(IModuleAccessGate), typeof(ModuleAccessGate))]
    [InlineData(typeof(ITenantResolver), typeof(TenantResolver))]
    [InlineData(typeof(ICompanyScopeGuard), typeof(CompanyScopeGuard))]
    [InlineData(typeof(IBranchScopeResolver), typeof(BranchScopeResolver))]
    [InlineData(typeof(ITenantContextResolver), typeof(TenantContextResolver))]
    public void AddApplication_RegistersPlatformServices(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Contains(services, d => d.ServiceType == serviceType && d.ImplementationType == implementationType);
    }

    [Fact]
    public void AddApplication_RegistersAccessServicesAsScoped()
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Equal(ServiceLifetime.Scoped, services.Single(d => d.ServiceType == typeof(IGridQuery)).Lifetime);
        Assert.Equal(ServiceLifetime.Scoped, services.Single(d => d.ServiceType == typeof(ITenantContextResolver)).Lifetime);
    }

    [Fact]
    public void AddApplication_LimitsHandlerAndValidatorScanningToRegisteredNamespaces()
    {
        var applicationAssembly = typeof(ApplicationLayerRegistration).Assembly;
        var services = new ServiceCollection().AddApplication();

        var scanned = services
            .Where(d => d.ServiceType.IsGenericType
                && d.ImplementationType?.Assembly == applicationAssembly
                && IsScannedContract(d.ServiceType.GetGenericTypeDefinition()))
            .Select(d => d.ImplementationType!)
            .ToList();

        Assert.NotEmpty(scanned);
        Assert.All(scanned, t => Assert.True(ApplicationLayerRegistration.IsRegistered(t), t.FullName));
    }

    [Fact]
    public void AddApplication_RegistersPipelineBehaviorsInOrder()
    {
        var services = new ServiceCollection().AddApplication();

        var behaviors = services
            .Where(d => d.ServiceType == typeof(IPipelineBehavior<,>))
            .Select(d => d.ImplementationType)
            .Where(t => t?.Assembly == typeof(ApplicationLayerRegistration).Assembly)
            .ToList();

        Assert.Equal(
            [typeof(LoggingBehavior<,>), typeof(RequestValidationBehavior<,>), typeof(IdempotencyBehavior<,>), typeof(PostingDateGuardBehavior<,>), typeof(IntercompanyMirroringBehavior<,>), typeof(UnitOfWorkBehavior<,>), typeof(OutboxBehavior<,>)],
            behaviors);
    }

    [Fact]
    public void AddApplication_RegistersMapperAndTenancyOptions()
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Contains(services, d => d.ServiceType == typeof(IMapper));
        Assert.Contains(services, d => d.ServiceType == typeof(IOptions<>));
    }

    [Fact]
    public void AddApplication_AutoMapperConfiguration_AddsPlatformProfile()
    {
        var services = new ServiceCollection().AddApplication();
        var expression = new MapperConfigurationExpression();
        var provider = new Mock<IServiceProvider>();
        provider.Setup(p => p.GetService(typeof(IServiceProvider))).Returns(provider.Object);

        var configurations = services
            .Where(d => d.ServiceType == typeof(IConfigureOptions<MapperConfigurationExpression>))
            .Select(d => (IConfigureOptions<MapperConfigurationExpression>)(d.ImplementationInstance ?? d.ImplementationFactory!(provider.Object)))
            .ToList();
        foreach (var configuration in configurations)
        {
            configuration.Configure(expression);
        }

        Assert.NotEmpty(configurations);
        var mapper = new MapperConfiguration(expression, NullLoggerFactory.Instance).CreateMapper();
        Assert.Equal("ACME", mapper.Map<CompanyDto>(new Company("acme", "Acme SA")).Code);
        Assert.Equal("Due", mapper.Map<FatturaFacile.Application.Operations.Alerts.AlertDto>(new FatturaFacile.Domain.Operations.Alert("Due")).Title);
    }

    [Theory]
    [InlineData(typeof(CreateCompanyCommandHandler), true)]
    [InlineData(typeof(TenantResolver), true)]
    [InlineData(typeof(GetTranslationsQueryHandler), true)]
    [InlineData(typeof(FatturaFacile.Application.Operations.Alerts.CreateAlertCommandHandler), true)]
    [InlineData(typeof(FatturaFacile.Application.Settings.DocumentTemplates.SaveDocumentTemplateCommandHandler), true)]
    [InlineData(typeof(SavePriceListCommandHandler), true)]
    [InlineData(typeof(CatalogRegistration), true)]
    [InlineData(typeof(SaveQuoteCommandHandler), true)]
    [InlineData(typeof(DocumentTotalsCalculator), true)]
    [InlineData(typeof(FatturaFacile.Application.Sales.SalesRegistration), false)]
    [InlineData(typeof(FatturaFacile.Application.Sales.SalesDocumentCalculator), false)]
    [InlineData(typeof(CatalogMappingProfile), false)]
    [InlineData(typeof(GridQuery), false)]
    [InlineData(typeof(LoggingBehavior<,>), false)]
    [InlineData(typeof(ApplicationLayerRegistration), false)]
    [InlineData(typeof(string), false)]
    public void IsRegistered_ChecksNamespacePrefix(Type type, bool expected) =>
        Assert.Equal(expected, ApplicationLayerRegistration.IsRegistered(type));

    [Fact]
    public void IsRegistered_TypeWithoutNamespace_IsFalse() =>
        Assert.False(ApplicationLayerRegistration.IsRegistered(new { Value = 1 }.GetType()));

    [Fact]
    public void IsRegistered_TypeOutsideApplication_IsFalse() =>
        Assert.False(ApplicationLayerRegistration.IsRegistered(typeof(Platform.Access.BranchScopeTests)));

    [Fact]
    public void IsRegistered_NullType_Throws() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationLayerRegistration.IsRegistered(null!));

    [Fact]
    public void RegisteredNamespaces_IncludeTheCoreBoundedContexts() =>
        Assert.All(["FatturaFacile.Application.Banking.Iso20022", "FatturaFacile.Application.Banking.Rules", "FatturaFacile.Application.Banking.Statements", "FatturaFacile.Application.Buying.Requisitions", "FatturaFacile.Application.Catalog", "FatturaFacile.Application.Crm", "FatturaFacile.Application.Iam", "FatturaFacile.Application.Inventory", "FatturaFacile.Application.ItalianVat", "FatturaFacile.Application.Ledger", "FatturaFacile.Application.Operations", "FatturaFacile.Application.Payables", "FatturaFacile.Application.Platform", "FatturaFacile.Application.Privacy", "FatturaFacile.Application.Procurement", "FatturaFacile.Application.Purchases", "FatturaFacile.Application.Sales.BillingPlans", "FatturaFacile.Application.Sales.BoundedContext", "FatturaFacile.Application.Sales.BlanketAgreements", "FatturaFacile.Application.Sales.DeliveryNotes", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Application.Sales.Invoices", "FatturaFacile.Application.Sales.Kpis", "FatturaFacile.Application.Sales.Commissions", "FatturaFacile.Application.Sales.CreditNotes", "FatturaFacile.Application.Sales.DeclarationsOfIntent", "FatturaFacile.Application.Sales.NumberingSeries", "FatturaFacile.Application.Sales.Orders", "FatturaFacile.Application.Sales.PaymentImports", "FatturaFacile.Application.Sales.Receivables", "FatturaFacile.Application.Sales.Tax", "FatturaFacile.Application.Sales.Pricing", "FatturaFacile.Application.Sales.Quotes", "FatturaFacile.Application.Sales.Returns", "FatturaFacile.Application.Sdi", "FatturaFacile.Application.Settings", "FatturaFacile.Application.SwissEbill", "FatturaFacile.Application.SwissFiscal", "FatturaFacile.Application.SwissVat.Adjustments", "FatturaFacile.Application.SwissVat.Bezugsteuer", "FatturaFacile.Application.SwissVat.Returns", "FatturaFacile.Application.SwissVat.Setup", "FatturaFacile.Application.Translations"], expected => Assert.Contains(expected, ApplicationLayerRegistration.RegisteredNamespaces));

    [Fact]
    public void AddApplication_RegistersEveryHandlerAndValidatorOfTheAssembly()
    {
        var registered = new ServiceCollection().AddApplication()
            .Select(d => d.ImplementationType)
            .ToHashSet();

        // The legacy handlers under the Features namespaces are used by the desktop composition root only.
        var missing = typeof(ApplicationLayerRegistration).Assembly.GetTypes()
            .Where(t => IsScannedImplementation(t) && !registered.Contains(t))
            .Select(t => t.FullName)
            .ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public void AddApplication_AddsEveryMappingProfileOfTheAssembly()
    {
        using var provider = new ServiceCollection().AddLogging().AddApplication().BuildServiceProvider();
        var added = provider.GetRequiredService<IConfigurationProvider>().Internal().Profiles
            .Select(p => p.Name)
            .ToHashSet(StringComparer.Ordinal);

        // The legacy profile under Common is used by the desktop composition root only.
        var missing = typeof(ApplicationLayerRegistration).Assembly.GetTypes()
            .Where(t => t is { IsAbstract: false } && t.IsSubclassOf(typeof(Profile))
                && t != typeof(FatturaFacile.Application.Common.Mappings.MappingProfile)
                && !added.Contains(t.FullName!))
            .Select(t => t.FullName)
            .ToList();

        Assert.Empty(missing);
    }

    /// <summary>
    /// Tells whether the container has to register a type. A validator that is not visible is a part another validator builds
    /// itself (it takes arguments the container cannot give).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns>True when the scan has to pick it up.</returns>
    private static bool IsScannedImplementation(Type type) =>
        type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false, Namespace: { } area }
        && !area.Split('.').Contains("Features")
        && type.GetInterfaces().Any(i => i.IsGenericType && IsScannedContract(i.GetGenericTypeDefinition()) && (type.IsVisible || i.GetGenericTypeDefinition() != typeof(IValidator<>)));

    private static bool IsScannedContract(Type definition) =>
        definition == typeof(IRequestHandler<,>)
        || definition == typeof(IRequestHandler<>)
        || definition == typeof(INotificationHandler<>)
        || definition == typeof(IValidator<>);
}
