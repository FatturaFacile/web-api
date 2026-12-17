// <copyright file="StartStatusPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>Validates <see cref="StartStatusPeriodCommand"/>.</summary>
public sealed class StartStatusPeriodCommandValidator : AbstractValidator<StartStatusPeriodCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartStatusPeriodCommandValidator"/> class.</summary>
    public StartStatusPeriodCommandValidator()
    {
        this.Check<StartStatusPeriodCommand>((command, failures) =>
            LifecycleValidation.Reason(failures, command.Reason, string.Equals(command.Status, EmploymentStatuses.Suspended, StringComparison.Ordinal) ? Presence.Required : Presence.Optional));
    }
}
