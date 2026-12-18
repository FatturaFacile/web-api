// <copyright file="CancelLeaveRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Validates <see cref="CancelLeaveRequestCommand"/>.</summary>
public sealed class CancelLeaveRequestCommandValidator : AbstractValidator<CancelLeaveRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelLeaveRequestCommandValidator"/> class.</summary>
    public CancelLeaveRequestCommandValidator()
    {
        this.Check<CancelLeaveRequestCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
            if (command.Reason.Or(fallback: null) is { Length: < 3 })
            {
                ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
            }
        });
    }
}
