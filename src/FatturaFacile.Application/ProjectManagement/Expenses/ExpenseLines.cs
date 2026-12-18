// <copyright file="ExpenseLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Turns the lines of a request into the lines of a report.</summary>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
public sealed class ExpenseLines(IRepository<PrjProject> projects, IRepository<PrjWbsNode> nodes)
{
    /// <summary>Resolves the lines: a line with the identifier of an existing line keeps it, any other line is new.</summary>
    /// <param name="report">The report.</param>
    /// <param name="inputs">The lines as sent.</param>
    /// <param name="existing">The lines the report has now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines in the order sent, each with whether it is new.</returns>
    public Task<IReadOnlyList<(PrjExpenseItem Item, bool IsNew)>> ResolveAsync(
        PrjExpenseReport report,
        IReadOnlyList<ExpenseLineInput> inputs,
        IEnumerable<PrjExpenseItem> existing,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(existing);
        return ResolveCoreAsync(report, inputs, existing, cancellationToken);
    }

    private static void Fill(PrjExpenseItem item, ExpenseLineInput line, ExpensePrice price, PrjProject project)
    {
        item.ExpenseDate = line.ExpenseDate.Value!.Value;
        item.ProjectId = project.Id;
        item.WbsNodeId = line.WbsNodeId.Value;
        item.CategoryCode = line.CategoryCode.Value!;
        item.Description = line.Description.Value!;
        item.Amount = price.Amount;
        item.Currency = price.Currency;
        item.ExchangeRate = price.ExchangeRate;
        item.VatRate = price.VatRate;
        item.VatAmount = price.VatAmount;
        item.IsBillable = line.IsBillable.Value ?? false;
        item.IsReimbursable = line.IsReimbursable.Value ?? true;
        item.MileageKm = price.MileageKm;
        item.MileageRate = price.MileageRate;
    }

    private async Task<IReadOnlyList<(PrjExpenseItem Item, bool IsNew)>> ResolveCoreAsync(
        PrjExpenseReport report,
        IReadOnlyList<ExpenseLineInput> inputs,
        IEnumerable<PrjExpenseItem> existing,
        CancellationToken cancellationToken)
    {
        var projectIds = inputs.Select(i => i.ProjectId.Value!.Value).Distinct().ToList();
        var known = (await projects.ListAsync(p => projectIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var nodeIds = inputs.Where(i => i.WbsNodeId.Value is not null).Select(i => i.WbsNodeId.Value!.Value).Distinct().ToList();
        var tree = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id);
        var pool = existing.ToDictionary(i => i.Id);
        var resolved = new List<(PrjExpenseItem Item, bool IsNew)>(inputs.Count);
        for (var index = 0; index < inputs.Count; index++)
        {
            var line = inputs[index];
            var at = string.Create(CultureInfo.InvariantCulture, $"items.{index}.");
            var project = known.GetValueOrDefault(line.ProjectId.Value!.Value);
            if (project is null || PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
            {
                throw TimesheetErrors.UnknownProject(at + "project_id");
            }

            if (line.WbsNodeId.Value is { } nodeId && (!tree.TryGetValue(nodeId, out var node) || node.ProjectId != project.Id))
            {
                throw TimesheetErrors.NodeNotInProject(at + "wbs_node_id");
            }

            var price = ExpenseRules.Price(line, report.Currency, at + "amount");
            var current = line.Id.Value is { } id && pool.Remove(id, out var found) ? found : null;
            var item = current ?? new PrjExpenseItem { ExpenseReportId = report.Id };
            Fill(item, line, price, project);
            if (current is null)
            {
                item.AssignCompany(project.CompanyId);
            }

            resolved.Add((item, current is null));
        }

        return resolved;
    }
}
