// <copyright file="FeatureCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The AI features that consume tokens (Laravel "FeatureCode"); "all" is a budget scope only.
/// </summary>
public static class FeatureCodes
{
    /// <summary>The whole company (budgets only).</summary>
    public const string All = "all";

    /// <summary>Document recognition.</summary>
    public const string Ocr = "ocr";

    /// <summary>The copilot.</summary>
    public const string Copilot = "copilot";

    /// <summary>Drafting of emails.</summary>
    public const string EmailDrafting = "email_drafting";

    /// <summary>Knowledge search.</summary>
    public const string Rag = "rag";

    /// <summary>The accounting assistant.</summary>
    public const string AccountingAssistant = "accounting_assistant";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 32;

    /// <summary>Gets the features that execute AI calls.</summary>
    public static IReadOnlyList<string> Features { get; } = [Ocr, Copilot, EmailDrafting, Rag, AccountingAssistant];

    /// <summary>Gets the values a budget accepts: the features and "all".</summary>
    public static IReadOnlyList<string> BudgetValues { get; } = [Ocr, Copilot, EmailDrafting, Rag, AccountingAssistant, All];
}
