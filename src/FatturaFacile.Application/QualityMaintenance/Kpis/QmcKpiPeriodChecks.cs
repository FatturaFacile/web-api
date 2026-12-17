// <copyright file="QmcKpiPeriodChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The rules of a reporting period.</summary>
public static class QmcKpiPeriodChecks
{
    /// <summary>Checks the days of a period.</summary>
    /// <param name="request">The request.</param>
    /// <param name="failures">The failures found so far.</param>
    public static void Check(IKpiPeriodRequest request, ICollection<ValidationFailure> failures)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(failures);
        var from = QmcKpiPeriod.Parse(request.From);
        var to = QmcKpiPeriod.Parse(request.To);
        if (request.From is not null && from is null)
        {
            ContractRules.Add(failures, "from", "The from field must be a valid date.");
        }

        if (request.To is not null && to is null)
        {
            ContractRules.Add(failures, "to", "The to field must be a valid date.");
        }

        if (from > to)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }
    }
}
