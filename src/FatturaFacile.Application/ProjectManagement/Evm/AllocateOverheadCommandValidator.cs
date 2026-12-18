// <copyright file="AllocateOverheadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Validates <see cref="AllocateOverheadCommand"/>.</summary>
public sealed partial class AllocateOverheadCommandValidator : AbstractValidator<AllocateOverheadCommand>
{
    private const decimal MaxAmount = 999_999_999_999m;
    private const int MaxItems = 500;

    /// <summary>Initializes a new instance of the <see cref="AllocateOverheadCommandValidator"/> class.</summary>
    /// <param name="costCenters">The cost centres.</param>
    /// <param name="projects">The projects.</param>
    public AllocateOverheadCommandValidator(IRepository<ControllingCostCenter> costCenters, IRepository<PrjProject> projects)
    {
        ArgumentNullException.ThrowIfNull(costCenters);
        ArgumentNullException.ThrowIfNull(projects);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            Form(command, failures);
            if (command.CostCenterId.Value is { } center && !await costCenters.AnyAsync(c => c.Id == center, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "cost_center_id", "The selected cost center is invalid.");
            }

            var ids = command.ProjectIds.Value ?? [];
            for (var index = 0; index < ids.Count; index++)
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"project_ids.{index}");
                if (!Guid.TryParse(ids[index], out var id))
                {
                    ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
                }
                else if (!await projects.AnyAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, field, "The selected project is invalid.");
                }
            }
        });
    }

    [GeneratedRegex("^[A-Za-z0-9._-]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex KeyPattern { get; }

    private static void Form(AllocateOverheadCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.Text(failures, "run_key", command.RunKey, Presence.Required, 40);
        if (command.RunKey.Value is { Length: > 0 } key && !KeyPattern.IsMatch(key))
        {
            ContractRules.Add(failures, "run_key", "The run key field format is invalid.");
        }

        _ = ContractRules.Filled(failures, "cost_center_id", command.CostCenterId, Presence.Required);
        ContractRules.Amount(failures, "pool_amount", command.PoolAmount, Presence.Required, 0m, MaxAmount, minExclusive: true);
        var hasStart = ContractRules.Filled(failures, "period_start", command.PeriodStart, Presence.Required);
        var hasEnd = ContractRules.Filled(failures, "period_end", command.PeriodEnd, Presence.Required);
        if (hasStart && hasEnd && command.PeriodEnd.Value < command.PeriodStart.Value)
        {
            ContractRules.Add(failures, "period_end", "The period end field must be a date after or equal to period start.");
        }

        ContractRules.OneOf(failures, "driver", command.Driver, Presence.Required, PrjLedgerVocabulary.Drivers);
        var custom = string.Equals(command.Driver.Value, PrjLedgerVocabulary.DriverCustomWeights, StringComparison.Ordinal);
        var weights = command.Weights.Value;
        if (custom && (weights is null || weights.Count == 0))
        {
            ContractRules.Add(failures, "weights", "The weights field is required when driver is custom_weights.");
        }

        if (weights is not null)
        {
            CheckWeights(failures, weights);
        }

        if (command.ProjectIds.Value is { Count: > MaxItems })
        {
            ContractRules.Add(failures, "project_ids", "The project ids field must not have more than 500 items.");
        }
    }

    private static void CheckWeights(ICollection<ValidationFailure> failures, IReadOnlyDictionary<string, decimal> weights)
    {
        if (weights.Count > MaxItems)
        {
            ContractRules.Add(failures, "weights", "The weights field must not have more than 500 items.");
        }

        foreach (var (key, weight) in weights)
        {
            if (weight is < 0m or > MaxAmount)
            {
                var field = "weights." + key;
                ContractRules.Add(failures, field, weight < 0m ? $"The {ContractRules.Label(field)} field must be greater than or equal to 0." : $"The {ContractRules.Label(field)} field must not be greater than {MaxAmount.ToString("0", CultureInfo.InvariantCulture)}.");
            }
        }
    }
}
