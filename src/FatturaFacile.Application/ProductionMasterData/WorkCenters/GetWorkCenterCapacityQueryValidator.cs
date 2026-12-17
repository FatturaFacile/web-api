// <copyright file="GetWorkCenterCapacityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Validates the capacity window: both days, in order, at most 366 days.</summary>
public sealed class GetWorkCenterCapacityQueryValidator : AbstractValidator<GetWorkCenterCapacityQuery>
{
    private const int MaxDays = 366;

    /// <summary>Initializes a new instance of the <see cref="GetWorkCenterCapacityQueryValidator"/> class.</summary>
    public GetWorkCenterCapacityQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (string.IsNullOrWhiteSpace(query.From))
            {
                ContractRules.Add(failures, "from", "The from field is required.");
            }

            if (string.IsNullOrWhiteSpace(query.To))
            {
                ContractRules.Add(failures, "to", "The to field is required.");
            }

            var from = QueryRules.Date(failures, "from", query.From);
            var to = QueryRules.Date(failures, "to", query.To);
            if (from is { } first && to is { } last && (last < first || last.DayNumber - first.DayNumber >= MaxDays))
            {
                MasterDataRules.Invalid(failures, "to");
            }
        });
    }
}
