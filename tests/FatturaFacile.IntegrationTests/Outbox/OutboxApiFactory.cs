// <copyright file="OutboxApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The API without the background relay, so that the tests decide the state of the messages.</summary>
public sealed class OutboxApiFactory : ApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Outbox:RelayEnabled"] = "false";
    }
}
