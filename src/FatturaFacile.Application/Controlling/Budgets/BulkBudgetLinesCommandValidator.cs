// <copyright file="BulkBudgetLinesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="BulkBudgetLinesCommand"/>.</summary>
public sealed class BulkBudgetLinesCommandValidator : AbstractValidator<BulkBudgetLinesCommand>
{
    private const decimal Limit = 99_999_999_999_999m;

    private const decimal PercentLimit = 9999.9999m;

    /// <summary>Initializes a new instance of the <see cref="BulkBudgetLinesCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public BulkBudgetLinesCommandValidator(ControllingLookups lookups)
    {
        this.Check((command, failures) =>
        {
            if (command.Lines.Count is < 1 or > 500)
            {
                ContractRules.Add(failures, "lines", "The lines field must have between 1 and 500 items.");
                return;
            }

            for (var index = 0; index < command.Lines.Count; index++)
            {
                CheckLine(failures, command.Lines[index], Prefix(index));
            }
        });
        this.CheckLookups((command, failures, cancellationToken) => CheckLookupsAsync(command, failures, lookups, cancellationToken));
    }

    private static string Prefix(int index) => string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");

    private static void CheckLine(ICollection<ValidationFailure> failures, BudgetLineInput line, string prefix)
    {
        var presence = line.Id.Value is null ? Presence.Required : Presence.Optional;
        ContractRules.OneOf(failures, prefix + "nature_type", line.NatureType, presence, ControllingContract.Natures);
        ContractRules.OneOf(failures, prefix + "distribution_driver", line.DistributionDriver, Presence.Optional, BudgetContract.Drivers);
        ContractRules.Text(failures, prefix + "account_code", line.AccountCode, Presence.Optional, 40);
        ClmValidation.ExactLength(failures, prefix + "country_code", line.CountryCode, Presence.Optional, 2);
        ContractRules.Text(failures, prefix + "region_code", line.RegionCode, Presence.Optional, 16);
        ContractRules.Amount(failures, prefix + "annual_total", line.AnnualTotal, Presence.Optional, -Limit, Limit);
        ContractRules.Amount(failures, prefix + "target_quantity", line.TargetQuantity, Presence.Optional, 0m, Limit);
        ContractRules.Amount(failures, prefix + "target_margin_percent", line.TargetMarginPercent, Presence.Optional, -PercentLimit, PercentLimit);
        if (line.Weights.Value is { } weights && (weights.Count != 12 || weights.Any(w => w is < 0m or > Limit)))
        {
            ContractRules.Add(failures, prefix + "weights", $"The {prefix}weights field must have 12 items of at least 0.");
        }

        foreach (var (month, _) in line.Months.Where(m => m.Value is < -Limit or > Limit))
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"{prefix}month_{month:D2}");
            ContractRules.Add(failures, field, $"The {field} field is out of range.");
        }
    }

    private static async Task CheckLookupsAsync(BulkBudgetLinesCommand command, ICollection<ValidationFailure> failures, ControllingLookups lookups, CancellationToken cancellationToken)
    {
        var centers = new Dictionary<Guid, bool>();
        var jobs = new Dictionary<Guid, bool>();
        for (var index = 0; index < Math.Min(command.Lines.Count, 500); index++)
        {
            var line = command.Lines[index];
            if (line.CostCenterId.Value is { } center)
            {
                if (!centers.TryGetValue(center, out var known))
                {
                    centers[center] = known = await lookups.CenterExistsAsync(center, cancellationToken).ConfigureAwait(false);
                }

                if (!known)
                {
                    ContractRules.Add(failures, Prefix(index) + "cost_center_id", "The selected cost center id is invalid.");
                }
            }

            if (line.JobId.Value is { } job)
            {
                if (!jobs.TryGetValue(job, out var known))
                {
                    jobs[job] = known = await lookups.JobExistsAsync(job, cancellationToken).ConfigureAwait(false);
                }

                if (!known)
                {
                    ContractRules.Add(failures, Prefix(index) + "job_id", "The selected job id is invalid.");
                }
            }
        }
    }
}
