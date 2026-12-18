// <copyright file="GetAbsencePlanQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="GetAbsencePlanQuery"/>.</summary>
public sealed class GetAbsencePlanQueryValidator : AbstractValidator<GetAbsencePlanQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetAbsencePlanQueryValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public GetAbsencePlanQueryValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<GetAbsencePlanQuery>((query, failures) => ShiftPeriodRules.Check(failures, query.From, query.To));
        this.CheckLookups<GetAbsencePlanQuery>((query, failures, cancellationToken) => hr.DepartmentAsync(failures, "department_id", new Optional<Guid?>(query.DepartmentId), cancellationToken));
    }
}
