// <copyright file="LedgerRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.AccountingTemplates;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Application.Ledger.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerRegistrationTests
{
    [Fact]
    public void AddLedger_RegistersTheScopedServices()
    {
        var services = new ServiceCollection();

        var result = services.AddLedger();

        Assert.Same(services, result);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerAccountPresenter) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerUiCopy) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(DefaultMappingWriter) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(AccountingTemplateEngine) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(PostingAccountResolver) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerSettingsComposer) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(LedgerAccountingAccess) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(ClosingActor) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(FiscalCalendarRepositories) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(FiscalYearOpener) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(PeriodCloseChecklistService) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(PeriodClosingService) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(YearEndClosingWorkflow) && d.Lifetime == ServiceLifetime.Scoped);
    }

    [Fact]
    public void AddLedger_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => LedgerRegistration.AddLedger(null!));
}
