// <copyright file="RecordConditionReadingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Validates <see cref="RecordConditionReadingsCommand"/>.</summary>
public sealed class RecordConditionReadingsCommandValidator : AbstractValidator<RecordConditionReadingsCommand>
{
    private const int MaxReadings = 500;

    private const decimal MaxValue = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RecordConditionReadingsCommandValidator"/> class.</summary>
    /// <param name="rules">The condition rules.</param>
    public RecordConditionReadingsCommandValidator(IRepository<QmcConditionRule> rules)
    {
        this.Check((command, failures) =>
        {
            if (command.Readings.Count is 0 or > MaxReadings)
            {
                ContractRules.Add(failures, "readings", "The readings field must hold between 1 and 500 items.");
                return;
            }

            for (var index = 0; index < command.Readings.Count; index++)
            {
                var reading = command.Readings[index];
                if (reading.RuleId is null)
                {
                    ContractRules.Add(failures, Key(index, "rule_id"), "The rule id field is required.");
                }

                if (reading.Value is not { } value || Math.Abs(value) > MaxValue)
                {
                    ContractRules.Add(failures, Key(index, "value"), "The value field is required and must be a number in range.");
                }

                if (reading.Source is { Length: > 30 })
                {
                    ContractRules.Add(failures, Key(index, "source"), "The source field must not be greater than 30 characters.");
                }
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            var ids = command.Readings.Take(MaxReadings).Select(x => x.RuleId ?? Guid.Empty).Where(x => x != Guid.Empty).Distinct().ToList();
            var known = (await rules.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToHashSet();
            for (var index = 0; index < command.Readings.Count && index < MaxReadings; index++)
            {
                if (command.Readings[index].RuleId is { } rule && !known.Contains(rule))
                {
                    ContractRules.Add(failures, Key(index, "rule_id"), "The selected rule id is invalid.");
                }
            }
        });
    }

    private static string Key(int index, string field) => string.Create(CultureInfo.InvariantCulture, $"readings.{index}.{field}");
}
