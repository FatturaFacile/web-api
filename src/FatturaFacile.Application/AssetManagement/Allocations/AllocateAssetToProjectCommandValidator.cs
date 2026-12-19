// <copyright file="AllocateAssetToProjectCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Allocations;

/// <summary>
/// Validates <see cref="AllocateAssetToProjectCommand"/> (Laravel "AllocateProjectAssetRequest"). The project must be a project of the
/// company.
/// </summary>
public sealed class AllocateAssetToProjectCommandValidator : AbstractValidator<AllocateAssetToProjectCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int NotesLimit = 2000;

    /// <summary>Initializes a new instance of the <see cref="AllocateAssetToProjectCommandValidator"/> class.</summary>
    /// <param name="projects">The projects.</param>
    public AllocateAssetToProjectCommandValidator(IProjectLookup projects)
    {
        ArgumentNullException.ThrowIfNull(projects);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "project_id", command.ProjectId, Presence.Required);
            AssetRules.DecimalPlaces(failures, "hourly_rate", command.HourlyRate, 2, 0m, MaxMoney);
            AssetRules.DecimalPlaces(failures, "daily_rate", command.DailyRate, 2, 0m, MaxMoney);
            AssetRules.DecimalPlaces(failures, "utilized_hours", command.UtilizedHours, 2, 0m, MaxMoney);
            AssetRules.DecimalPlaces(failures, "utilized_days", command.UtilizedDays, 2, 0m, MaxMoney);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, NotesLimit);
            if (command.AllocatedFrom.Value is { } start && command.AllocatedTo.Value is { } end && end < start)
            {
                ContractRules.Add(failures, "allocated_to", "The allocated to field must be a date after or equal to allocated from.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ProjectId.Value is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "project_id", "The selected project id is invalid.");
            }
        });
    }
}
