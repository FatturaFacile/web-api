// <copyright file="ChildcareMessageDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Childcare;

/// <summary>The directions of a message.</summary>
public static class ChildcareMessageDirections
{
    /// <summary>From the kindergarten to the family.</summary>
    public const string ToFamily = "to_family";

    /// <summary>From the family to the kindergarten.</summary>
    public const string FromFamily = "from_family";
}
