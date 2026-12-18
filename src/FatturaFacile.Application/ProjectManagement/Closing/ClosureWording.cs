// <copyright file="ClosureWording.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>The words of the checks of the closure of a project, in the language of the request; the English text is the fallback.</summary>
/// <param name="translator">The translator.</param>
public sealed class ClosureWording(ITranslator translator)
{
    private static readonly Dictionary<string, string> Fallbacks = new(StringComparer.Ordinal)
    {
        [ClosureChecklist.OpenTimesheets] = ":count timesheets are still draft, submitted or rejected.",
        [ClosureChecklist.PendingExpenses] = ":count expenses are waiting for approval.",
        [ClosureChecklist.UnbilledTimeAndMaterials] = "Approved billable hours and costs of :amount have not been invoiced.",
        [ClosureChecklist.UnbilledMilestones] = ":count completed milestones have not been invoiced.",
        [ClosureChecklist.DraftInvoices] = ":count draft invoices of the project have not been issued.",
        [ClosureChecklist.UnbilledRecognisedRevenue] = "Recognised revenue exceeds invoiced revenue by :amount: invoice it before closing.",
        [ClosureChecklist.OpenCommitments] = "Purchase orders of :amount are still open on the project.",
    };

    /// <summary>Describes an issue.</summary>
    /// <param name="issue">The issue.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    public Task<string> DescribeAsync(ClosureIssue issue, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(issue);
        return DescribeCoreAsync(issue, cancellationToken);
    }

    private async Task<string> DescribeCoreAsync(ClosureIssue issue, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["count"] = issue.Count.ToString(CultureInfo.InvariantCulture),
            ["amount"] = issue.Amount.ToString("0.00", CultureInfo.InvariantCulture),
        };
        var text = await translator.TranslateAsync("prj.closing." + issue.Code, locale: null, values, cancellationToken).ConfigureAwait(false);
        return text ?? Fallbacks[issue.Code].Replace(":count", (string)values["count"]!, StringComparison.Ordinal).Replace(":amount", (string)values["amount"]!, StringComparison.Ordinal);
    }
}
