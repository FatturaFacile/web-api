// <copyright file="TravelBalanceDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The directions of the balance of a reconciled trip.</summary>
public static class TravelBalanceDirections
{
    /// <summary>The company owes the difference to the employee.</summary>
    public const string OwedToEmployee = "owed_to_employee";

    /// <summary>The employee owes the difference back to the company.</summary>
    public const string OwedByEmployee = "owed_by_employee";

    /// <summary>Nothing is owed either way.</summary>
    public const string Settled = "settled";
}
