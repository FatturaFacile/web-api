// <copyright file="SwissVatRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.SwissVat;
using FatturaFacile.Application.SwissVat.Adjustments;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class SwissVatRegistrationTests
{
    [Fact]
    public void AddSwissVat_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => SwissVatRegistration.AddSwissVat(null!));

    [Fact]
    public void AddSwissVat_ReturnsSameCollection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddSwissVat());
    }

    [Fact]
    public void AddSwissVat_RegistersTheConfigProviderAsScoped()
    {
        var services = new ServiceCollection().AddSwissVat();

        var descriptor = Assert.Single(services, d => d.ServiceType == typeof(SwissVatConfigProvider));
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    [Theory]
    [InlineData(typeof(IRequestHandler<GetSwissVatConfigQuery, SwissVatSettingsDto>), typeof(GetSwissVatConfigQueryHandler))]
    [InlineData(typeof(IRequestHandler<SaveSwissVatConfigCommand, SwissVatSettingsDto>), typeof(SaveSwissVatConfigCommandHandler))]
    [InlineData(typeof(IRequestHandler<ListSssSectorsQuery, IReadOnlyList<SssSectorDto>>), typeof(ListSssSectorsQueryHandler))]
    [InlineData(typeof(IRequestHandler<ListSwissVatTaxCodesQuery, IReadOnlyList<SwissVatTaxCodeDto>>), typeof(ListSwissVatTaxCodesQueryHandler))]
    [InlineData(typeof(IRequestHandler<SaveSwissVatTaxCodeCommand, SwissVatTaxCodeDto>), typeof(SaveSwissVatTaxCodeCommandHandler))]
    [InlineData(typeof(IRequestHandler<ListInputTaxAdjustmentsQuery, IReadOnlyList<SwissVatAdjustmentDto>>), typeof(ListInputTaxAdjustmentsQueryHandler))]
    [InlineData(typeof(IRequestHandler<SaveInputTaxAdjustmentCommand, SwissVatAdjustmentDto>), typeof(SaveInputTaxAdjustmentCommandHandler))]
    [InlineData(typeof(IRequestHandler<DeleteInputTaxAdjustmentCommand, bool>), typeof(DeleteInputTaxAdjustmentCommandHandler))]
    [InlineData(typeof(IRequestHandler<ApproveInputTaxAdjustmentCommand, SwissVatAdjustmentDto>), typeof(ApproveInputTaxAdjustmentCommandHandler))]
    [InlineData(typeof(IValidator<SaveSwissVatConfigCommand>), typeof(SaveSwissVatConfigCommandValidator))]
    [InlineData(typeof(IValidator<SaveSwissVatTaxCodeCommand>), typeof(SaveSwissVatTaxCodeCommandValidator))]
    [InlineData(typeof(IValidator<SaveInputTaxAdjustmentCommand>), typeof(SaveInputTaxAdjustmentCommandValidator))]
    public void AddApplication_RegistersTheSwissVatHandlersAndValidators(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Contains(services, d => d.ServiceType == serviceType && d.ImplementationType == implementationType);
    }

    [Fact]
    public void RegisteredNamespaces_IncludeTheSwissVatApiButNotTheDesktopClassesOfTheRootNamespace()
    {
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(SaveSwissVatConfigCommandHandler)));
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(SaveInputTaxAdjustmentCommandHandler)));
        Assert.False(ApplicationLayerRegistration.IsRegistered(typeof(SwissVatRegistration)));
        Assert.Contains("FatturaFacile.Application.SwissVat.Setup", ApplicationLayerRegistration.RegisteredNamespaces);
        Assert.Contains("FatturaFacile.Application.SwissVat.Adjustments", ApplicationLayerRegistration.RegisteredNamespaces);
    }
}
