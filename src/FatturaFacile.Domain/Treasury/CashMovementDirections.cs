// <copyright file="CashMovementDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The directions of a cash register movement (Laravel "CashMovement::In" and "CashMovement::Out").
/// </summary>
public static class CashMovementDirections
{
    /// <summary>Cash comes into the register (a receipt).</summary>
    public const string In = "in";

    /// <summary>Cash leaves the register (a payment).</summary>
    public const string Out = "out";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [In, Out];
}
