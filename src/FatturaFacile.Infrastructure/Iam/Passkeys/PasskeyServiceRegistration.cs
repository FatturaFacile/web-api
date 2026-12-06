// <copyright file="PasskeyServiceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Passkeys;
using Fido2NetLib;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Iam.Passkeys;

/// <summary>
/// Registers the WebAuthn relying party. The ceremony store and the service use TryAdd registration, so a host can replace
/// them (for example with a distributed store).
/// </summary>
public static class PasskeyServiceRegistration
{
    /// <summary>
    /// Registers the passkey services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The configuration holding the "Passkeys" section.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddPasskeys(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddMemoryCache();
        _ = services.Configure<PasskeyOptions>(configuration.GetSection(PasskeyOptions.SectionName));
        services.TryAddSingleton<IPasskeyCeremonyStore, MemoryPasskeyCeremonyStore>();
        services.TryAddSingleton<IFido2>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<PasskeyOptions>>().Value;
            return new Fido2(new Fido2Configuration
            {
                RPID = settings.RelyingPartyId,
                RPName = settings.RelyingPartyName,
                Origins = new HashSet<string>(settings.Origins, StringComparer.Ordinal),
            });
        });
        services.TryAddSingleton<IPasskeyService, Fido2PasskeyService>();
        return services;
    }
}
