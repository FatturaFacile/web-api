// <copyright file="ConvertRpAllocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="ConvertRpAllocationCommand"/>.</summary>
public sealed class ConvertRpAllocationCommandValidator : AbstractValidator<ConvertRpAllocationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConvertRpAllocationCommandValidator"/> class.</summary>
    /// <param name="projects">The projects.</param>
    public ConvertRpAllocationCommandValidator(IRepository<PrjProject> projects)
    {
        this.CheckLookups<ConvertRpAllocationCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.ProjectId.Or(fallback: null) is { } projectId && !await projects.AnyAsync(p => p.Id == projectId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "project_id", "The selected project id is invalid.");
            }
        });
    }
}
