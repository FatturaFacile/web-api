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

/// <summary>Handles <see cref="GetUnbilledHoursQuery"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="entries">The entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="contacts">The contacts.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class GetUnbilledHoursQueryHandler(PrjAccess access, IRepository<PrjTimeEntry> entries, IRepository<PrjProject> projects, IRepository<PrjWbsNode> nodes, IRepository<Contact> contacts)
    : IRequestHandler<GetUnbilledHoursQuery, UnbilledDto>
{
    /// <inheritdoc/>
    public Task<UnbilledDto> Handle(GetUnbilledHoursQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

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
        var projectIds = found.Select(e => e.ProjectId).Distinct().ToList();
        var owners = (await projects.ListAsync(p => projectIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var contactIds = owners.Values.Select(p => p.ContactId).Distinct().ToList();
        var clients = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var nodeIds = found.Where(e => e.WbsNodeId != null).Select(e => e.WbsNodeId!.Value).Distinct().ToList();
        var titles = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id, n => n.Title);

        var groups = found.GroupBy(e => (e.ProjectId, e.WbsNodeId)).Select(group =>
        {
            var project = owners.GetValueOrDefault(group.Key.ProjectId);
            return new UnbilledGroupDto
            {
                ClientId = project?.ContactId,
                ClientName = project is null ? null : clients.GetValueOrDefault(project.ContactId),
                ProjectId = group.Key.ProjectId,
                ProjectName = project?.Name,
                WbsNodeId = group.Key.WbsNodeId,
                WbsName = group.Key.WbsNodeId is { } nodeId ? titles.GetValueOrDefault(nodeId) : null,
                Hours = group.Sum(e => e.HoursWorked),
                Amount = group.Sum(e => e.TotalCharge),
                Entries = group.Select(e => new UnbilledEntryDto
                {
                    Id = e.Id,
                    EmployeeId = e.UserId,
                    Date = e.WorkDate,
                    Hours = e.HoursWorked,
                    Rate = e.ChargeRate,
                    Amount = e.TotalCharge,
                    Description = e.WorkSummary,
                }).ToList(),
            };
        }).ToList();

        return new UnbilledDto
        {
            Groups = groups,
            Totals = new UnbilledTotalsDto { Hours = found.Sum(e => e.HoursWorked), Amount = found.Sum(e => e.TotalCharge) },
        };
    }
}
