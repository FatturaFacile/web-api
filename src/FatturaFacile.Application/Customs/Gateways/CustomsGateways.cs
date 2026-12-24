// <copyright file="CustomsGateways.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Gateways;

/// <summary>Picks the channel of a company.</summary>
public static class CustomsGateways
{
    /// <summary>Gets the gateway of a channel.</summary>
    /// <param name="channel">The channel, see <see cref="CustomsChannels"/>.</param>
    /// <param name="year">The year of simulated numbers.</param>
    /// <returns>The gateway.</returns>
    public static ICustomsGateway For(string channel, int year) => channel switch
    {
        CustomsChannels.Edec => new EdecCustomsGateway(),
        CustomsChannels.Passar => new SandboxCustomsGateway(CustomsChannels.Passar, "CH", year),
        CustomsChannels.Aida => new SandboxCustomsGateway(CustomsChannels.Aida, "IT", year),
        _ => new LocalCustomsGateway(),
    };
}
