// <copyright file="GetApprovalsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="GetApprovalsQuery"/>.</summary>
public sealed class GetApprovalsQueryValidator : AbstractValidator<GetApprovalsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetApprovalsQueryValidator"/> class.</summary>
    public GetApprovalsQueryValidator()
    {
        this.Check<GetApprovalsQuery>((query, failures) =>
        {
            if (query.Year is { } year && year is < 2000 or > 2100)
            {
                ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
            }

            if (query.Month is { } month && month is < 1 or > 12)
            {
                ContractRules.Add(failures, "month", "The month field must be between 1 and 12.");
            }

            if (query.Jurisdiction is { } jurisdiction && !AttJurisdictions.All.Contains(jurisdiction, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "jurisdiction", "The selected jurisdiction is invalid.");
            }
        });
    }
}
