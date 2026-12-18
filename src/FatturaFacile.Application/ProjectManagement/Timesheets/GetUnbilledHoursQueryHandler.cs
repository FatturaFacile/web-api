// <copyright file="GetUnbilledHoursQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>
/// Handles <see cref="GetUnbilledHoursQuery"/>: the approved billable hours and expense lines that wait for invoicing, by
/// project and WBS node. An expense line leaves the queue once the invoice of its cost entry exists.
/// </summary>
/// <param name="access">The access.</param>
/// <param name="entries">The entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="expenseItems">The expense lines.</param>
/// <param name="expenseReports">The expense reports.</param>
/// <param name="costs">The cost entries.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GetUnbilledHoursQueryHandler(
    PrjAccess access,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects,
    IRepository<PrjWbsNode> nodes,
    IRepository<Contact> contacts,
    IRepository<PrjExpenseItem> expenseItems,
    IRepository<PrjExpenseReport> expenseReports,
    IRepository<PrjCostEntry> costs) : IRequestHandler<GetUnbilledHoursQuery, UnbilledDto>
{
    /// <inheritdoc/>
    public Task<UnbilledDto> Handle(GetUnbilledHoursQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Converted(PrjExpenseItem line) => Math.Round(line.Amount * line.ExchangeRate, 2, MidpointRounding.AwayFromZero);

    private async Task<UnbilledDto> HandleCoreAsync(GetUnbilledHoursQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var projectId = request.ProjectId;
        DateOnly? upTo = string.IsNullOrEmpty(request.UpTo) ? null : DateOnly.ParseExact(request.UpTo, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var found = (await entries
            .ListAsync(
                e => e.BillingStatus == PrjTimesheetVocabulary.ReadyToBill && e.IsBillable && e.InvoiceId == null
                    && (projectId == null || e.ProjectId == projectId) && (upTo == null || e.WorkDate <= upTo),
                cancellationToken)
            .ConfigureAwait(false))
            .OrderBy(e => e.WorkDate)
            .ToList();
        var expenses = await WaitingExpensesAsync(projectId, upTo, cancellationToken).ConfigureAwait(false);
        var projectIds = found.Select(e => e.ProjectId).Concat(expenses.Select(e => e.ProjectId)).Distinct().ToList();
        var owners = (await projects.ListAsync(p => projectIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var contactIds = owners.Values.Select(p => p.ContactId).Distinct().ToList();
        var clients = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var nodeIds = found.Select(e => e.WbsNodeId).Concat(expenses.Select(e => e.WbsNodeId)).OfType<Guid>().Distinct().ToList();
        var titles = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Title);
        var reportIds = expenses.Select(e => e.ExpenseReportId).Distinct().ToList();
        var employees = (await expenseReports.ListAsync(r => reportIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.EmployeeUserId);

        var keys = found.Select(e => (e.ProjectId, e.WbsNodeId)).Concat(expenses.Select(e => (e.ProjectId, e.WbsNodeId))).Distinct().ToList();
        var groups = keys.ConvertAll(key =>
        {
            var project = owners.GetValueOrDefault(key.ProjectId);
            var hours = found.Where(e => e.ProjectId == key.ProjectId && e.WbsNodeId == key.WbsNodeId).ToList();
            var lines = expenses.Where(e => e.ProjectId == key.ProjectId && e.WbsNodeId == key.WbsNodeId).ToList();
            return new UnbilledGroupDto
            {
                ClientId = project?.ContactId,
                ClientName = project is null ? null : clients.GetValueOrDefault(project.ContactId),
                ProjectId = key.ProjectId,
                ProjectName = project?.Name,
                WbsNodeId = key.WbsNodeId,
                WbsName = key.WbsNodeId is { } nodeId ? titles.GetValueOrDefault(nodeId) : null,
                Hours = hours.Sum(e => e.HoursWorked),
                Amount = hours.Sum(e => e.TotalCharge),
                ExpenseAmount = lines.Sum(Converted),
                Entries =
                [
                    .. hours.Select(e => new UnbilledEntryDto
                    {
                        Id = e.Id,
                        EmployeeId = e.UserId,
                        Date = e.WorkDate,
                        Hours = e.HoursWorked,
                        Rate = e.ChargeRate,
                        Amount = e.TotalCharge,
                        Description = e.WorkSummary,
                    }),
                    .. lines.Select(e => new UnbilledEntryDto
                    {
                        Type = "expense",
                        Id = e.Id,
                        CategoryCode = e.CategoryCode,
                        EmployeeId = employees.GetValueOrDefault(e.ExpenseReportId),
                        Date = e.ExpenseDate,
                        Amount = Converted(e),
                        Description = e.Description,
                    }),
                ],
            };
        });

        return new UnbilledDto
        {
            Groups = groups,
            Totals = new UnbilledTotalsDto { Hours = found.Sum(e => e.HoursWorked), Amount = found.Sum(e => e.TotalCharge), Expenses = expenses.Sum(Converted) },
        };
    }

    private async Task<List<PrjExpenseItem>> WaitingExpensesAsync(Guid? projectId, DateOnly? upTo, CancellationToken cancellationToken)
    {
        var ready = await expenseItems
            .ListAsync(
                e => e.BillingStatus == PrjTimesheetVocabulary.ReadyToBill && e.IsBillable
                    && (projectId == null || e.ProjectId == projectId) && (upTo == null || e.ExpenseDate <= upTo),
                cancellationToken)
            .ConfigureAwait(false);
        var entryIds = ready.Where(e => e.ProjectCostEntryId != null).Select(e => e.ProjectCostEntryId).ToList();
        var invoiced = (await costs.ListAsync(c => entryIds.Contains(c.Id) && c.InvoiceId != null, cancellationToken).ConfigureAwait(false)).Select(c => (Guid?)c.Id).ToHashSet();
        return [.. ready.Where(e => !invoiced.Contains(e.ProjectCostEntryId)).OrderBy(e => e.ExpenseDate).ThenBy(e => e.Id)];
    }
}
