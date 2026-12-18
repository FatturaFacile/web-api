// <copyright file="RejectLeaveRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="RejectLeaveRequestCommand"/>.</summary>
public sealed class RejectLeaveRequestCommandValidator : AbstractValidator<RejectLeaveRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectLeaveRequestCommandValidator"/> class.</summary>
    public RejectLeaveRequestCommandValidator()
    {
        this.Check<RejectLeaveRequestCommand>((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000));
    }
}
