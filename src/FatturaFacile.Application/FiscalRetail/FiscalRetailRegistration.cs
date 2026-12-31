// <copyright file="FiscalRetailRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Registers the services of fiscal retail.</summary>
public static class FiscalRetailRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddFiscalRetail(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<CorrispettiviDayLock>()
            .AddScoped<CorrispettiviAggregator>()
            .AddScoped<CorrispettiviTransmitter>()
            .AddScoped<CommercialDocumentIssuer>()
            .AddScoped<CommercialDocumentPresenter>()
            .AddScoped<GiftCardLedger>()
            .AddScoped<RetailChannelFeed>()
            .AddScoped<RetailClock>()
            .AddScoped<RetailPromotionReader>()
            .AddScoped<RetailPromotionWriter>()
            .AddScoped<RetailStockReader>()
            .AddScoped<RetailTicketPricer>()
            .AddScoped<RetailReturnDocument>()
            .AddScoped<RetailReturnService>()
            .AddScoped<RetailRefunds>()
            .AddScoped<RetailSalePromotions>()
            .AddScoped<RetailHoldGuard>()
            .AddScoped<RetailTicketService>()
            .AddScoped<RetailTicketPresenter>()
            .AddScoped<RetailOfflineSales>();
    }
}
