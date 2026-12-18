// <copyright file="GetPortfolioScurveQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Validates <see cref="GetPortfolioScurveQuery"/>.</summary>
public sealed class GetPortfolioScurveQueryValidator : AbstractValidator<GetPortfolioScurveQuery>
{
    private const int MaxProjects = 200;

    /// <summary>Initializes a new instance of the <see cref="GetPortfolioScurveQueryValidator"/> class.</summary>
    /// <param name="projects">The projects.</param>
    public GetPortfolioScurveQueryValidator(IRepository<PrjProject> projects)
    {
        ArgumentNullException.ThrowIfNull(projects);
        this.CheckLookups(async (query, failures, cancellationToken) =>
        {
            if (query.ProjectIds.Count > MaxProjects)
            {
                ContractRules.Add(failures, "project_ids", "The project ids field must not have more than 200 items.");
                return;
            }

            for (var index = 0; index < query.ProjectIds.Count; index++)
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"project_ids.{index}");
                if (!Guid.TryParse(query.ProjectIds[index], out var id))
                {
                    ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
                }
                else if (!await projects.AnyAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, field, "The selected project is invalid.");
                }
            }

            if (query.Granularity is { Length: > 0 } granularity && !PrjLedgerVocabulary.Granularities.Contains(granularity, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "granularity", "The selected granularity is invalid.");
            }

            var from = Day(failures, "from", query.From);
            var to = Day(failures, "to", query.To);
            if (from is { } start && to is { } end && end < start)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }

    private static DateOnly? Day(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (DateOnly.TryParse(value, CultureInfo.InvariantCulture, out var day))
        {
            return day;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid date.");
        return null;
    }
}
