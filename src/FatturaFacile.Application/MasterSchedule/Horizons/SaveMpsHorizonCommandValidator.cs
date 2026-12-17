// <copyright file="SaveMpsHorizonCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MasterSchedule.Horizons;

/// <summary>Validates <see cref="SaveMpsHorizonCommand"/>.</summary>
public sealed class SaveMpsHorizonCommandValidator : AbstractValidator<SaveMpsHorizonCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveMpsHorizonCommandValidator"/> class.</summary>
    /// <param name="calendars">The working calendars.</param>
    public SaveMpsHorizonCommandValidator(IRepository<ManufacturingWorkingCalendar> calendars)
    {
        this.Check(Fields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.WorkingCalendarId is { } id && !await calendars.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
            {
                failures.Add(new ValidationFailure("working_calendar_id", "The selected working calendar is invalid."));
            }
        });
    }

    private static void Fields(SaveMpsHorizonCommand command, ICollection<ValidationFailure> failures)
    {
        Require(failures, "code", !string.IsNullOrWhiteSpace(command.Code) && command.Code.Length <= 48);
        Require(failures, "name", !string.IsNullOrWhiteSpace(command.Name) && command.Name.Length <= 160);
        Require(failures, "horizon_start", command.HorizonStart is not null);
        Require(failures, "horizon_end", command.HorizonEnd is null || command.HorizonStart is null || command.HorizonEnd >= command.HorizonStart);
        Require(failures, "anchor_date", command.AnchorDate is not null);
        Require(failures, "bucket_granularity", MpsVocabulary.Granularities.Contains(command.BucketGranularity, StringComparer.Ordinal));
        Require(failures, "frozen_time_fence_days", command.FrozenTimeFenceDays is >= 0 and <= 3650);
        Require(failures, "slushy_time_fence_days", command.SlushyTimeFenceDays is >= 0 and <= 3650);
        Require(failures, "liquid_time_fence_days", command.LiquidTimeFenceDays is >= 0 and <= 3650);
        Require(failures, "net_demand_consumption_rule", MpsVocabulary.Rules.Contains(command.NetDemandConsumptionRule, StringComparer.Ordinal));
        Require(failures, "consumption_backward_buckets", command.ConsumptionBackwardBuckets is null or (>= 0 and <= 12));
        Require(failures, "consumption_forward_buckets", command.ConsumptionForwardBuckets is null or (>= 0 and <= 12));
    }

    private static void Require(ICollection<ValidationFailure> failures, string field, bool valid)
    {
        if (!valid)
        {
            failures.Add(new ValidationFailure(field, $"The {field.Replace('_', ' ')} is invalid."));
        }
    }
}
