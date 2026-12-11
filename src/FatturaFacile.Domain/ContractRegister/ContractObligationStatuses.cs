// <copyright file="ContractObligationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The stored states of a contract obligation or milestone. An open item past its due day is overdue: that is derived, never stored.
/// </summary>
public static class ContractObligationStatuses
{
    /// <summary>The item is still to be done.</summary>
    public const string Open = "open";

    /// <summary>The item was done.</summary>
    public const string Completed = "completed";

    /// <summary>The item no longer applies.</summary>
    public const string Waived = "waived";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Completed, Waived];
}
