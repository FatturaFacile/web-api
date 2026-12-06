// <copyright file="CommissionAccrualBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "CommissionAccrualBases".
/// </summary>
public static class CommissionAccrualBases
{
    /// <summary>
    /// The code "invoiced".
    /// </summary>
    public const string Invoiced = "invoiced";

    /// <summary>
    /// The code "collected".
    /// </summary>
    public const string Collected = "collected";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Invoiced, Collected];
}
