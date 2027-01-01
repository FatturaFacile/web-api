// <copyright file="CrmContactRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The roles a contact plays in an account.</summary>
public static class CrmContactRoles
{
    /// <summary>The "decision_maker" value.</summary>
    public const string DecisionMaker = "decision_maker";

    /// <summary>The "influencer" value.</summary>
    public const string Influencer = "influencer";

    /// <summary>The "champion" value.</summary>
    public const string Champion = "champion";

    /// <summary>The "evaluator" value.</summary>
    public const string Evaluator = "evaluator";

    /// <summary>The "blocker" value.</summary>
    public const string Blocker = "blocker";

    /// <summary>The "economic_buyer" value.</summary>
    public const string EconomicBuyer = "economic_buyer";

    /// <summary>The "technical_buyer" value.</summary>
    public const string TechnicalBuyer = "technical_buyer";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [DecisionMaker, Influencer, Champion, Evaluator, Blocker, EconomicBuyer, TechnicalBuyer];
}
