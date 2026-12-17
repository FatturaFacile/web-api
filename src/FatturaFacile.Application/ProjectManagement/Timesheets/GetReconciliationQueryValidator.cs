// <copyright file="GetReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="GetReconciliationQuery"/>.</summary>
public sealed class GetReconciliationQueryValidator : AbstractValidator<GetReconciliationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetReconciliationQueryValidator"/> class.</summary>
    public GetReconciliationQueryValidator()
    {
        this.Check((command, failures) => TimesheetRules.Range(failures, command.From, command.To));
    }
}
