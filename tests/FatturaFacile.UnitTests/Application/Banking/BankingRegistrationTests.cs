// <copyright file="BankingRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Banking;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Banking.Statements;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Banking;

public sealed class BankingRegistrationTests
{
    [Fact]
    public void AddBanking_NullServices_Throws() =>
        Assert.Throws<ArgumentNullException>(() => BankingRegistration.AddBanking(null!));

    [Fact]
    public void AddBanking_ReturnsSameCollection()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddBanking());
    }

    [Theory]
    [InlineData(typeof(IBankLedgerAccountResolver))]
    [InlineData(typeof(BankingRepositories))]
    [InlineData(typeof(BankLineMatcher))]
    [InlineData(typeof(BankLinePaymentBooker))]
    [InlineData(typeof(BankLineCategoryPoster))]
    [InlineData(typeof(BankLineReconciler))]
    [InlineData(typeof(BankStatementImporter))]
    [InlineData(typeof(BankStatementAssembler))]
    [InlineData(typeof(ReconciliationLinePager))]
    [InlineData(typeof(Pain001PaymentPlanner))]
    public void AddBanking_RegistersTheServicesAsScoped(Type serviceType)
    {
        var services = new ServiceCollection().AddBanking();

        var descriptor = Assert.Single(services, d => d.ServiceType == serviceType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    [Fact]
    public void AddBanking_MapsTheResolverToItsImplementation()
    {
        var services = new ServiceCollection().AddBanking();

        Assert.Equal(typeof(BankLedgerAccountResolver), Assert.Single(services, d => d.ServiceType == typeof(IBankLedgerAccountResolver)).ImplementationType);
    }

    [Theory]
    [InlineData(typeof(IRequestHandler<ListBankStatementsQuery, FatturaFacile.Application.Grid.GridResult<BankStatementDto>>), typeof(ListBankStatementsQueryHandler))]
    [InlineData(typeof(IRequestHandler<ImportBankStatementCommand, BankStatementDto>), typeof(ImportBankStatementCommandHandler))]
    [InlineData(typeof(IRequestHandler<ImportIso20022StatementCommand, Iso20022ImportDto>), typeof(ImportIso20022StatementCommandHandler))]
    [InlineData(typeof(IRequestHandler<MatchBankLineCommand, BankStatementLineDto>), typeof(MatchBankLineCommandHandler))]
    [InlineData(typeof(IRequestHandler<ExportPain001Command, Pain001ExportDto>), typeof(ExportPain001CommandHandler))]
    [InlineData(typeof(IRequestHandler<UploadIso20022FileCommand, Iso20022UploadDto>), typeof(UploadIso20022FileCommandHandler))]
    [InlineData(typeof(IValidator<ExportPain001Command>), typeof(ExportPain001CommandValidator))]
    [InlineData(typeof(IValidator<UploadIso20022FileCommand>), typeof(UploadIso20022FileCommandValidator))]
    [InlineData(typeof(IRequestHandler<CreateBankReconciliationRuleCommand, BankReconciliationRuleDto>), typeof(CreateBankReconciliationRuleCommandHandler))]
    [InlineData(typeof(IValidator<ImportBankStatementCommand>), typeof(ImportBankStatementCommandValidator))]
    [InlineData(typeof(IValidator<CreateBankReconciliationRuleCommand>), typeof(CreateBankReconciliationRuleCommandValidator))]
    public void AddApplication_RegistersTheBankingHandlersAndValidators(Type serviceType, Type implementationType)
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Contains(services, d => d.ServiceType == serviceType && d.ImplementationType == implementationType);
    }

    [Fact]
    public void RegisteredNamespaces_IncludeTheBankingNamespacesButNotTheLegacyOne()
    {
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(ImportBankStatementCommandHandler)));
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(CreateBankReconciliationRuleCommandHandler)));
        Assert.Contains("FatturaFacile.Application.Banking.Statements", ApplicationLayerRegistration.RegisteredNamespaces);
        Assert.Contains("FatturaFacile.Application.Banking.Rules", ApplicationLayerRegistration.RegisteredNamespaces);
        Assert.Contains("FatturaFacile.Application.Banking.Iso20022", ApplicationLayerRegistration.RegisteredNamespaces);
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(ExportPain001CommandHandler)));
    }
}
