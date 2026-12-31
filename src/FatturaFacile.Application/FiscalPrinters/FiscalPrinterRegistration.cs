// <copyright file="FiscalPrinterRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Registers the fiscal printer services.</summary>
public static class FiscalPrinterRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddFiscalPrinters(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<FiscalDevicePresenter>()
            .AddScoped<FiscalReceiptPresenter>()
            .AddScoped<FiscalDeviceGateway>()
            .AddScoped<FiscalOpenDay>()
            .AddScoped<FiscalReceiptDraftFactory>()
            .AddScoped<FiscalClosurePresenter>()
            .AddScoped<FiscalClosureTransmitter>()
            .AddScoped<FiscalClosureLedgerPoster>()
            .AddScoped<FiscalClosureCompleter>()
            .AddScoped<IPaymentTerminal, Ep2PaymentTerminal>()
            .AddScoped<IPaymentTerminal, CloudPaymentTerminal>()
            .AddScoped<IPaymentTerminal, TwintPaymentTerminal>()
            .AddScoped<PaymentTerminalService>()
            .AddScoped<FiscalReceiptIssuer>();
    }
}
