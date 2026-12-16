// <copyright file="BudgetAuditSubjects.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The records the budget audit trail is about.</summary>
public static class BudgetAuditSubjects
{
    /// <summary>A budget version.</summary>
    public const string Version = "version";

    /// <summary>A spend override.</summary>
    public const string Override = "override";

    /// <summary>A spend rule.</summary>
    public const string Rule = "rule";

    /// <summary>A commitment.</summary>
    public const string Commitment = "commitment";
}
