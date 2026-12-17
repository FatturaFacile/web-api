// <copyright file="GetOeeReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Checks <see cref="GetOeeReportQuery"/>.</summary>
public sealed class GetOeeReportQueryValidator : AbstractValidator<GetOeeReportQuery>
{
    private const int MaxDays = 366;

    private static readonly string[] Granularities = ["real_time", "shift", "daily", "weekly", "monthly", "custom_range"];

    /// <summary>Initializes a new instance of the <see cref="GetOeeReportQueryValidator"/> class.</summary>
    /// <param name="centers">The work centers.</param>
    /// <param name="machines">The machines.</param>
    public GetOeeReportQueryValidator(IRepository<ManufacturingWorkCenter> centers, IRepository<ManufacturingMachine> machines)
    {
        this.Check(Fields);
        this.CheckLookups(async (query, failures, cancellationToken) =>
        {
            if (!string.IsNullOrEmpty(query.WorkCenterId)
                && !(Guid.TryParse(query.WorkCenterId, out var centerId) && await centers.AnyAsync(c => c.Id == centerId, cancellationToken).ConfigureAwait(false)))
            {
                MasterDataRules.Invalid(failures, "work_center_id");
            }

            if (!string.IsNullOrEmpty(query.MachineCenterId)
                && !(Guid.TryParse(query.MachineCenterId, out var machineId) && await machines.AnyAsync(m => m.Id == machineId, cancellationToken).ConfigureAwait(false)))
            {
                MasterDataRules.Invalid(failures, "machine_center_id");
            }
        });
    }

    private static void Fields(GetOeeReportQuery query, ICollection<ValidationFailure> failures)
    {
        if (string.IsNullOrEmpty(query.WorkCenterId) && string.IsNullOrEmpty(query.MachineCenterId))
        {
            ContractRules.Add(failures, "work_center_id", "The work center id field is required when machine center id is not present.");
        }

        var from = OeePeriod.Parse(query.From);
        var to = OeePeriod.Parse(query.To);
        if (from is null)
        {
            MasterDataRules.Invalid(failures, "from_datetime");
        }

        if (to is null || (from is { } start && (to <= start || (to.Value - start).TotalDays > MaxDays)))
        {
            MasterDataRules.Invalid(failures, "to_datetime");
        }

        if (!string.IsNullOrEmpty(query.Granularity) && !Granularities.Contains(query.Granularity, StringComparer.Ordinal))
        {
            MasterDataRules.Invalid(failures, "granularity");
        }
    }
}
