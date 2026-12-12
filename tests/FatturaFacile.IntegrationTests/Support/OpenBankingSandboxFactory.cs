// <copyright file="OpenBankingSandboxFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A host whose open banking provider is the sandbox simulator.</summary>
public sealed class OpenBankingSandboxFactory : ApiFactory
{
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["OpenBanking:Driver"] = "sandbox";
    }
}
