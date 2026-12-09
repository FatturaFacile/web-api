// <copyright file="MovementKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The kinds of movement of a ledger entry.
/// </summary>
public static class MovementKinds
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>The commission becomes payable at issuance (invoiced basis).</summary>
    public const string Accrual = "accrual";

    /// <summary>A reconciled collection releases commission (collected basis).</summary>
    public const string Release = "release";

    /// <summary>An undone reconciliation takes released commission back.</summary>
    public const string Reversal = "reversal";

    /// <summary>A credit note or a voided invoice reduces the commission.</summary>
    public const string CreditNote = "credit_note";
}
