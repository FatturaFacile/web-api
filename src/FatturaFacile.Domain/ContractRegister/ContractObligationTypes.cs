// <copyright file="ContractObligationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The kinds of item a contract register tracks, and who is in charge of one.
/// </summary>
public static class ContractObligationTypes
{
    /// <summary>A duty the contract imposes.</summary>
    public const string Obligation = "obligation";

    /// <summary>A milestone, which can carry an amount (a payment or the value of a deliverable).</summary>
    public const string Milestone = "milestone";

    /// <summary>The company itself is in charge.</summary>
    public const string OwnParty = "own";

    /// <summary>The counterparty is in charge.</summary>
    public const string CounterpartyParty = "counterparty";

    /// <summary>Gets the kinds of item.</summary>
    public static IReadOnlyList<string> All { get; } = [Obligation, Milestone];

    /// <summary>Gets who can be in charge of an item.</summary>
    public static IReadOnlyList<string> Parties { get; } = [OwnParty, CounterpartyParty];
}
