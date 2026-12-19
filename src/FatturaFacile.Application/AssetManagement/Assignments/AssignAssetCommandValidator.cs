// <copyright file="AssignAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Assignments;

/// <summary>
/// Validates <see cref="AssignAssetCommand"/> (Laravel "AssignAssetRequest"). The project must be a project of the company; the HR
/// departments module is not ported, so the department is only checked as an identifier.
/// </summary>
public sealed class AssignAssetCommandValidator : AbstractValidator<AssignAssetCommand>
{
    private const int NameLimit = 180;
    private const int NotesLimit = 2000;

    private static readonly string[] AssigneeTypes = ["employee", "department", "project", "site", "vehicle_operator"];

    /// <summary>Initializes a new instance of the <see cref="AssignAssetCommandValidator"/> class.</summary>
    /// <param name="locations">The locations.</param>
    /// <param name="projects">The projects.</param>
    public AssignAssetCommandValidator(IRepository<AssetLocation> locations, IProjectLookup projects)
    {
        ArgumentNullException.ThrowIfNull(locations);
        ArgumentNullException.ThrowIfNull(projects);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "assignee_type", command.AssigneeType, Presence.Required, AssigneeTypes);
            ContractRules.Text(failures, "assignee_name", command.AssigneeName, Presence.Required, NameLimit);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, NotesLimit);
            if (command.AssignedAt.Value is { } start && command.ExpectedReturnAt.Value is { } end && end < start)
            {
                ContractRules.Add(failures, "expected_return_at", "The expected return at field must be a date after or equal to assigned at.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.LocationId.Value is { } location && !await locations.AnyAsync(l => l.Id == location, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "location_id", "The selected location id is invalid.");
            }

            if (command.ProjectId.Value is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "project_id", "The selected project id is invalid.");
            }
        });
    }
}
