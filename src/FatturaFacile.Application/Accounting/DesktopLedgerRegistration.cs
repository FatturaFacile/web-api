// <copyright file="DesktopLedgerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Ledger.Settings;
using FatturaFacile.Application.Sales.Invoices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// Registers the services the desktop needs to book into the module journal: the journal posting chain of the module ledger (the
/// same classes the web application registers with AddLedger, without the rest of the module) and the desktop services built on it.
/// The infrastructure of the desktop supplies the module repositories, the tenant provider and the unit of work they work on.
/// </summary>
public static class DesktopLedgerRegistration
{
    /// <summary>
    /// Registers the journal posting chain and the desktop prima nota, fiscal calendar and legacy ledger migration.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddDesktopLedger(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<PostingAccountResolver>();
        services.TryAddScoped<ClosingActor>();
        services.TryAddScoped<FiscalYearOpener>();
        services.TryAddScoped<PeriodLockChecker>();
        services.TryAddScoped<IPeriodPermissions, DeniedPeriodPermissions>();
        services.TryAddScoped<IPostingDateGuard, PostingDateGuard>();
        services.TryAddScoped<FiscalPeriodResolver>();
        services.TryAddScoped<InvoiceExchangeRateFreezer>();
        services.TryAddScoped<AccountingCurrency>();
        services.TryAddScoped<LedgerPostingAccounts>();
        services.TryAddScoped<JournalNumberAssigner>();
        services.TryAddScoped<JournalSubledgerWriter>();
        services.TryAddScoped<JournalPostingService>();
        services.TryAddScoped<LedgerSourcePoster>();
        services.TryAddScoped<DesktopFiscalCalendar>();
        services.TryAddScoped<DesktopJournal>();
        services.TryAddScoped<LegacyLedgerMigrator>();

        return services;
    }
}
