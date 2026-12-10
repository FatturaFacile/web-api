// <copyright file="MobileRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Mobile.Payslips;
using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.Application.Mobile.Workforce;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Registration of the services of the mobile app.
/// </summary>
public static class MobileRegistration
{
    /// <summary>Registers the services of the mobile app: the device sessions, the push service, the sync, the attendance and the settings.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddMobile(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<MobileOptions>();
        _ = services.AddScoped<DeviceSessionService>();
        _ = services.AddScoped<CurrentDeviceResolver>();
        _ = services.AddScoped<MobileDeviceGate>();
        _ = services.AddScoped<MobilePushService>();
        _ = services.AddScoped<MobileSyncAccess>();
        _ = services.AddScoped<PayslipReadReceipts>();
        _ = services.AddScoped<IMobileAttendanceSource, RepositoryMobileAttendanceSource>();
        return services;
    }
}
