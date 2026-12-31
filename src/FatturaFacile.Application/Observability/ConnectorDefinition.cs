// <copyright file="ConnectorDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>An institutional connector that is monitored.</summary>
/// <param name="Key">The key.</param>
/// <param name="Country">The country: "CH", "IT" or "EU".</param>
/// <param name="Group">The group, such as "fiscal".</param>
/// <param name="Url">The probed address.</param>
/// <param name="Expected">The HTTP statuses that mean the service answers.</param>
public sealed record ConnectorDefinition(string Key, string Country, string Group, string Url, IReadOnlyList<int> Expected)
{
    /// <summary>Gets the translation key of the name.</summary>
    public string NameCode => "OBSERVABILITY.CONNECTOR." + Key.ToUpperInvariant();
}
