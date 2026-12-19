// <copyright file="ExpensePayoutChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>The channels an approved expense report is paid through.</summary>
public static class ExpensePayoutChannels
{
    /// <summary>A bank credit transfer file.</summary>
    public const string Pain001 = "pain001";

    /// <summary>The next payroll run.</summary>
    public const string Payroll = "payroll";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Pain001, Payroll];
}
