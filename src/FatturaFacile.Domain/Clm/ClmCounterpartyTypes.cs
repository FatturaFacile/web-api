// <copyright file="ClmCounterpartyTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The kinds of counterparty of a CLM contract.
/// </summary>
public static class ClmCounterpartyTypes
{
    /// <summary>The value "Customer".</summary>
    public const string Customer = "Customer";

    /// <summary>The value "Vendor".</summary>
    public const string Vendor = "Vendor";

    /// <summary>The value "Landlord".</summary>
    public const string Landlord = "Landlord";

    /// <summary>The value "Insurer".</summary>
    public const string Insurer = "Insurer";

    /// <summary>The value "Partner".</summary>
    public const string Partner = "Partner";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Customer, Vendor, Landlord, Insurer, Partner];
}
