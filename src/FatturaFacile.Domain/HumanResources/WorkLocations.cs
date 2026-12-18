// <copyright file="WorkLocations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>Where the work of a clock event or a day was done.</summary>
public static class WorkLocations
{
    /// <summary>At the office.</summary>
    public const string Office = "office";

    /// <summary>Remote work.</summary>
    public const string Remote = "remote";

    /// <summary>Smart working.</summary>
    public const string SmartWorking = "smart_working";

    /// <summary>At the site of a client.</summary>
    public const string ClientSite = "client_site";

    /// <summary>Out in the field.</summary>
    public const string Field = "field";

    /// <summary>Gets every location.</summary>
    public static IReadOnlyList<string> All { get; } = [Office, Remote, SmartWorking, ClientSite, Field];

    /// <summary>Tells whether the work is done at the home of the employee.</summary>
    /// <param name="location">The location.</param>
    /// <returns>True for remote work and smart working.</returns>
    public static bool IsHomeBased(string? location) =>
        string.Equals(location, Remote, StringComparison.Ordinal) || string.Equals(location, SmartWorking, StringComparison.Ordinal);
}
