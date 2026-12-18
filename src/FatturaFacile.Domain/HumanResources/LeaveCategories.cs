// <copyright file="LeaveCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The kinds of absence a leave type records.</summary>
public static class LeaveCategories
{
    /// <summary>Gets every accepted category.</summary>
    public static IReadOnlyList<string> All { get; } =
        ["vacation", "sick", "maternity", "paternity", "parental", "unpaid", "rol", "study", "bereavement", "military", "accident", "other"];

    /// <summary>Gets the categories drawn from an entitlement: a request beyond the available balance is refused.</summary>
    public static IReadOnlyList<string> Entitlement { get; } = ["vacation", "rol", "study"];
}
