// <copyright file="RevenueMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>
/// Revenue recognition of long-term contracts. Two methods are implemented: the percentage of completion (cost to cost: the percentage
/// complete is the actual cost over the estimated total cost, the larger of the budget at completion and the actual cost; the revenue is
/// the contract value times it, the whole actual cost is the cost of revenue; a manager may state the percentage instead, for instance from
/// a progress certificate) and the completed contract (nothing is recognised until the project is completed, then the contract value is
/// recognised and the whole actual cost becomes the cost of revenue).
/// </summary>
public static class RevenueMath
{
    /// <summary>Computes the cumulative revenue and cost of revenue a method recognises.</summary>
    /// <param name="method">The recognition method of the project.</param>
    /// <param name="status">The status of the project.</param>
    /// <param name="contractValue">The contract value.</param>
    /// <param name="actualCost">The actual cost to date.</param>
    /// <param name="budgetAtCompletion">The budget at completion.</param>
    /// <param name="overridePercent">The percentage complete stated by a manager, if any.</param>
    /// <returns>The figures.</returns>
    public static RecognitionFigures Recognise(string? method, string status, decimal contractValue, decimal actualCost, decimal budgetAtCompletion, decimal? overridePercent)
    {
        var estimated = Math.Max(budgetAtCompletion, actualCost);
        if (string.Equals(method, PrjVocabulary.RecognitionCompleted, StringComparison.Ordinal))
        {
            var done = string.Equals(status, PrjVocabulary.Completed, StringComparison.Ordinal) || string.Equals(status, PrjVocabulary.Closed, StringComparison.Ordinal);
            return new RecognitionFigures(done ? 1m : 0m, done ? contractValue : 0m, done ? actualCost : 0m, estimated);
        }

        var costRatio = estimated == 0m ? 0m : Math.Min(actualCost / estimated, 1m);
        var ratio = overridePercent is { } stated ? stated / 100m : costRatio;
        return new RecognitionFigures(ratio, contractValue * ratio, actualCost, estimated);
    }
}
