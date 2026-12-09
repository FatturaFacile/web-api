// <copyright file="AiTaskTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// What a model call is for (Laravel "AiTaskType"). The router sends the light tasks to a small or local model and keeps the
/// frontier model for the tasks that need reasoning.
/// </summary>
public static class AiTaskTypes
{
    /// <summary>Reading a structured draft out of unstructured text.</summary>
    public const string Extraction = "extraction";

    /// <summary>Choosing the account, the VAT code and the cost center of a transaction.</summary>
    public const string AccountingCoding = "accounting_coding";

    /// <summary>Classifying a text.</summary>
    public const string Classification = "classification";

    /// <summary>Tagging a text.</summary>
    public const string Tagging = "tagging";

    /// <summary>Translating a question into a structured query.</summary>
    public const string QueryTranslation = "query_translation";

    /// <summary>Writing a message.</summary>
    public const string Drafting = "drafting";

    /// <summary>Explaining an anomaly.</summary>
    public const string AnomalyReasoning = "anomaly_reasoning";

    /// <summary>Analysing a contract.</summary>
    public const string ContractAnalysis = "contract_analysis";

    /// <summary>A chat turn.</summary>
    public const string Chat = "chat";

    /// <summary>Determines whether a task goes to a small or local model.</summary>
    /// <param name="task">The task.</param>
    /// <returns>True for a light task.</returns>
    public static bool IsLight(string? task) =>
        string.Equals(task, Classification, StringComparison.Ordinal)
        || string.Equals(task, Tagging, StringComparison.Ordinal)
        || string.Equals(task, AccountingCoding, StringComparison.Ordinal)
        || string.Equals(task, QueryTranslation, StringComparison.Ordinal);
}
