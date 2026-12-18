// <copyright file="GetTimeComplianceAlertsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Validates <see cref="GetTimeComplianceAlertsQuery"/>.</summary>
public sealed class GetTimeComplianceAlertsQueryValidator : AbstractValidator<GetTimeComplianceAlertsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetTimeComplianceAlertsQueryValidator"/> class.</summary>
    public GetTimeComplianceAlertsQueryValidator()
    {
        this.Check<GetTimeComplianceAlertsQuery>((query, failures) =>
        {
            TimePeriodRules.Check(failures, query.From, query.To, limitToYear: true);
            if (query.Jurisdiction is { } jurisdiction && !TimeJurisdictions.All.Contains(jurisdiction.ToUpperInvariant(), StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "jurisdiction", "The selected jurisdiction is invalid.");
            }
        });
    }
}
