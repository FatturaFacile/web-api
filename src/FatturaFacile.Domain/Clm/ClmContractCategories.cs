// <copyright file="ClmContractCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The categories of a CLM contract.
/// </summary>
public static class ClmContractCategories
{
    /// <summary>The value "SalesMsa".</summary>
    public const string SalesMsa = "SalesMsa";

    /// <summary>The value "SaaSSubscription".</summary>
    public const string SaaSSubscription = "SaaSSubscription";

    /// <summary>The value "SupplierFramework".</summary>
    public const string SupplierFramework = "SupplierFramework";

    /// <summary>The value "FacilityLease".</summary>
    public const string FacilityLease = "FacilityLease";

    /// <summary>The value "Insurance".</summary>
    public const string Insurance = "Insurance";

    /// <summary>The value "Maintenance".</summary>
    public const string Maintenance = "Maintenance";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesMsa, SaaSSubscription, SupplierFramework, FacilityLease, Insurance, Maintenance];
}
