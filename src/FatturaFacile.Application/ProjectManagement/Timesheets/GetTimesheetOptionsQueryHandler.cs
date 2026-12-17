// <copyright file="GetTimesheetOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="GetTimesheetOptionsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="contacts">The contacts.</param>
public sealed class GetTimesheetOptionsQueryHandler(IRepository<PrjProject> projects, IRepository<PrjWbsNode> nodes, IRepository<Contact> contacts)
    : IRequestHandler<GetTimesheetOptionsQuery, TimesheetOptionsDto>
{
    /// <inheritdoc/>
    public Task<TimesheetOptionsDto> Handle(GetTimesheetOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TimesheetOptionsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var open = (await projects.ListAsync(p => p.Status != PrjVocabulary.Closed && p.Status != PrjVocabulary.Cancelled, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.ProjectNumber, StringComparer.Ordinal)
            .ToList();
        var ids = open.ConvertAll(p => p.Id);
        var tree = (await nodes.ListAsync(n => ids.Contains(n.ProjectId), cancellationToken).ConfigureAwait(false)).ToLookup(n => n.ProjectId);
        var contactIds = open.Select(p => p.ContactId).Distinct().ToList();
        var clients = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);

        return new TimesheetOptionsDto
        {
            Projects = open.ConvertAll(p => new OptionProjectDto
            {
                Id = p.Id,
                ProjectNumber = p.ProjectNumber,
                Name = p.Name,
                ClientName = clients.GetValueOrDefault(p.ContactId),
                IsBillableDefault = !string.Equals(p.BillingMethod, "fixed_price", StringComparison.Ordinal),
                WbsNodes = tree[p.Id].OrderBy(n => n.WbsCode, StringComparer.Ordinal).Select(n => new OptionNodeDto { Id = n.Id, Code = n.WbsCode, Name = n.Title }).ToList(),
            }),
            ActivityTypes = PrjTimesheetVocabulary.ActivityTypes.Select(code => new CodeOptionDto { Code = code, LabelKey = "PROJECT_TIMESHEETS.ACTIVITY_" + code }).ToList(),
            Currencies = ["CHF", "EUR"],
            ExpenseCategories = new[] { "TRAVEL", "MEALS", "LODGING", "MILEAGE", "MATERIALS", "OTHER" }.Select(code => new CodeOptionDto
            {
                Code = code,
                LabelKey = "PROJECT_TIMESHEETS.CATEGORY_" + code,
                IsMileage = string.Equals(code, "MILEAGE", StringComparison.Ordinal),
            }).ToList(),
            DefaultMileageRate = 0.70m,
            DefaultMileageRates = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["CHF"] = 0.70m, ["EUR"] = 0.45m },
        };
    }
}
