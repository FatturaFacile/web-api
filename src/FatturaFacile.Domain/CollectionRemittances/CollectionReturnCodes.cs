// <copyright file="CollectionReturnCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The value lists of the unpaid returns and of the customer risk.</summary>
public static class CollectionReturnCodes
{
    /// <summary>Gets the kinds of return.</summary>
    public static IReadOnlyList<string> ReturnTypes { get; } = ["UNPAID_RIBA", "SDD_R_TRANSACTION", "CH_LSV_REJECTION"];

    /// <summary>Gets the SEPA R-transactions.</summary>
    public static IReadOnlyList<string> RTransactions { get; } = ["REJECT", "RETURN", "REFUND", "REVERSAL", "REVOCATION"];

    /// <summary>Gets the risk statuses of a customer.</summary>
    public static IReadOnlyList<string> RiskStatuses { get; } = ["LOW", "MEDIUM", "HIGH", "BLOCKED"];
}
