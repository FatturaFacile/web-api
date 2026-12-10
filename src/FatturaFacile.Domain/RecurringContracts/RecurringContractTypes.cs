// <copyright file="RecurringContractTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The kinds of recurring contract.
/// </summary>
public static class RecurringContractTypes
{
    /// <summary>The value "maintenance".</summary>
    public const string Maintenance = "maintenance";

    /// <summary>The value "rental".</summary>
    public const string Rental = "rental";

    /// <summary>The value "software_license".</summary>
    public const string SoftwareLicense = "software_license";

    /// <summary>The value "service_subscription".</summary>
    public const string ServiceSubscription = "service_subscription";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Maintenance, Rental, SoftwareLicense, ServiceSubscription];
}
