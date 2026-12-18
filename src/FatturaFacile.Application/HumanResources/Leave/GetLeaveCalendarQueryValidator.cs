// <copyright file="GetLeaveCalendarQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="GetLeaveCalendarQuery"/>.</summary>
public sealed class GetLeaveCalendarQueryValidator : AbstractValidator<GetLeaveCalendarQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetLeaveCalendarQueryValidator"/> class.</summary>
    /// <param name="references">The reference checks.</param>
    public GetLeaveCalendarQueryValidator(HrReferences references)
    {
        this.Check<GetLeaveCalendarQuery>((query, failures) =>
        {
            if (query.From is null)
            {
                ContractRules.Add(failures, "from", "The from field is required.");
            }

            if (query.To is null)
            {
                ContractRules.Add(failures, "to", "The to field is required.");
            }

            if (query is { From: { } from, To: { } to } && (to < from || to.DayNumber - from.DayNumber > LeaveValidation.MaxPeriodDays))
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from and at most 366 days later.");
            }
        });
        this.CheckLookups<GetLeaveCalendarQuery>((query, failures, cancellationToken) =>
            references.DepartmentAsync(failures, "department_id", new Optional<Guid?>(query.DepartmentId), cancellationToken));
    }
}
