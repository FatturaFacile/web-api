// <copyright file="SettlementChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// How the commissions of an agent are paid.
/// </summary>
public static class SettlementChannels
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>The agent invoices the commissions.</summary>
    public const string Invoice = "invoice";

    /// <summary>The commissions are paid with the salary.</summary>
    public const string Salary = "salary";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoice, Salary];
}
