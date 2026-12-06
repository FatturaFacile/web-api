// <copyright file="CustomerHierarchyRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "CustomerHierarchyRoles".
/// </summary>
public static class CustomerHierarchyRoles
{
    /// <summary>
    /// The code "holding".
    /// </summary>
    public const string Holding = "holding";

    /// <summary>
    /// The code "subsidiary".
    /// </summary>
    public const string Subsidiary = "subsidiary";

    /// <summary>
    /// The code "branch_site".
    /// </summary>
    public const string BranchSite = "branch_site";

    /// <summary>
    /// The code "b2c_consumer".
    /// </summary>
    public const string B2cConsumer = "b2c_consumer";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Holding, Subsidiary, BranchSite, B2cConsumer];
}
