// <copyright file="PayablesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Registers the services of the accounts payable (supplier ledger) slice.
/// </summary>
public static class PayablesRegistration
{
    /// <summary>
    /// Adds the scoped services (the handlers and validators are discovered by the layer registration).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddPayables(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PayableEventLog>();
        _ = services.AddScoped<PayableOpenItemSynchronizer>();
        _ = services.AddScoped<SkontoTermsResolver>();
        _ = services.AddScoped<PayableSupplierNames>();
        _ = services.AddScoped<PayableItemReader>();
        _ = services.AddScoped<PayableItemPresenter>();
        _ = services.AddScoped<PayableItemHolds>();
        _ = services.AddScoped<OpenItemPresenter>();
        _ = services.AddScoped<PayableCandidates>();
        _ = services.AddScoped<PayableBatchPlanner>();
        _ = services.AddScoped<PayableBatchCriteriaResolver>();
        _ = services.AddScoped<PaymentRunWriter>();
        _ = services.AddScoped<PaymentRunGuard>();
        _ = services.AddScoped<PaymentRunLifecycle>();
        _ = services.AddScoped<PayableSettlementPoster>();
        _ = services.AddScoped<IPaymentRunJournalPoster, PaymentRunJournalPoster>();
        _ = services.AddScoped<PaymentRunItemCloser>();
        _ = services.AddScoped<PaymentRunExecutor>();
        _ = services.AddScoped<PayableBatchPresenter>();
        _ = services.AddScoped<PaymentRunPresenter>();
        _ = services.AddScoped<PaymentRunPlanCleaner>();
        _ = services.AddScoped<PaymentRunEditor>();
        _ = services.AddScoped<SupplierTermWriter>();
        _ = services.AddScoped<PayablesAgingReader>();
        return services;
    }
}
