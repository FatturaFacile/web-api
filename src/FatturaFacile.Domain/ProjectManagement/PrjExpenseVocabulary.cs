// <copyright file="PrjExpenseVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The statuses, categories and defaults of project expense reports.</summary>
public static class PrjExpenseVocabulary
{
    /// <summary>The report is being written.</summary>
    public const string Draft = "Draft";

    /// <summary>The report waits for a decision.</summary>
    public const string Submitted = "Submitted";

    /// <summary>The report was approved and booked on its projects.</summary>
    public const string Approved = "Approved";

    /// <summary>The report was sent back to the employee.</summary>
    public const string Rejected = "Rejected";

    /// <summary>The reimbursable amount was paid.</summary>
    public const string Paid = "Paid";

    /// <summary>The category priced as kilometres times a rate.</summary>
    public const string Mileage = "MILEAGE";

    /// <summary>The source type of the cost entry an approved line creates.</summary>
    public const string CostSource = "project_expense_item";

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Draft, Submitted, Approved, Rejected, Paid];

    /// <summary>Gets the categories of a line.</summary>
    public static IReadOnlyList<string> Categories { get; } = ["TRAVEL", "MEALS", "LODGING", Mileage, "MATERIALS", "OTHER"];

    /// <summary>Gets the currencies of a report.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR"];

    /// <summary>Gets the default mileage rate per kilometre by currency (the travel policy of the company overrides it).</summary>
    public static IReadOnlyDictionary<string, decimal> DefaultMileageRates { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["CHF"] = 0.70m, ["EUR"] = 0.45m };

    /// <summary>Tells whether the employee can still change a report.</summary>
    /// <param name="status">The status.</param>
    /// <returns>Whether the report is a draft or was rejected.</returns>
    public static bool IsEditable(string status) =>
        string.Equals(status, Draft, StringComparison.Ordinal) || string.Equals(status, Rejected, StringComparison.Ordinal);
}
