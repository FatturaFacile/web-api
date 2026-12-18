// <copyright file="GetShiftBoardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.TimeTracking;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="GetShiftBoardQuery"/>.</summary>
public sealed class GetShiftBoardQueryValidator : AbstractValidator<GetShiftBoardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetShiftBoardQueryValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public GetShiftBoardQueryValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<GetShiftBoardQuery>((query, failures) =>
        {
            ShiftPeriodRules.Check(failures, query.From, query.To);
            ContractRules.OneOf(failures, "canton", new Optional<string?>(query.Canton), Presence.Optional, SwissHolidayCalendar.Cantons);
        });
        this.CheckLookups<GetShiftBoardQuery>((query, failures, cancellationToken) => hr.DepartmentAsync(failures, "department_id", new Optional<Guid?>(query.DepartmentId), cancellationToken));
    }
}
