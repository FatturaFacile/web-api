// <copyright file="FiscalPrinterInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.FiscalPrinters;

/// <summary>Registers the driver dialects and the device connection.</summary>
public static class FiscalPrinterInfrastructureRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddFiscalPrinterInfrastructure(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddSingleton<IFiscalProtocolBuilder, EpsonFiscalXmlBuilder>()
            .AddSingleton<IFiscalProtocolBuilder, CustomProtocolBuilder>()
            .AddSingleton<IFiscalProtocolBuilder, RchProtocolBuilder>()
            .AddSingleton<IFiscalProtocolBuilder, AdeCloudProtocolBuilder>()
            .AddSingleton<IFiscalProtocolBuilder, SwissEscPosBuilder>()
            .AddSingleton<IFiscalDeviceConnection, NetworkFiscalDeviceConnection>()
            .AddScoped<IFiscalCorrispettiviRegister, EfFiscalCorrispettiviRegister>();
    }
}
