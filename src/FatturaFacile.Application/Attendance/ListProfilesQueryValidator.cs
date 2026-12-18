// <copyright file="ListProfilesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ListProfilesQuery"/>.</summary>
public sealed class ListProfilesQueryValidator : AbstractValidator<ListProfilesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListProfilesQueryValidator"/> class.</summary>
    public ListProfilesQueryValidator()
    {
        this.Check<ListProfilesQuery>((query, failures) =>
        {
            if (query.Jurisdiction is { } jurisdiction && !AttJurisdictions.All.Contains(jurisdiction.Trim().ToUpperInvariant(), StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "jurisdiction", "The selected jurisdiction is invalid.");
            }

            if (query.SecoRegime is { } regime && !AttRecordingRegimes.All.Contains(regime, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "seco_regime", "The selected seco regime is invalid.");
            }
        });
    }
}
