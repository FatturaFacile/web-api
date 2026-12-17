// <copyright file="CompleteQmcWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Validates <see cref="CompleteQmcWorkOrderCommand"/>.</summary>
public sealed class CompleteQmcWorkOrderCommandValidator : AbstractValidator<CompleteQmcWorkOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteQmcWorkOrderCommandValidator"/> class.</summary>
    public CompleteQmcWorkOrderCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "cause", command.Cause, Presence.Optional, 5000);
            ContractRules.Text(failures, "remedy", command.Remedy, Presence.Optional, 5000);
            ContractRules.Text(failures, "failure_code", command.FailureCode, Presence.Optional, 60);
        });
    }
}
