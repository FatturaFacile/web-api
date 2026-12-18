// <copyright file="CancelOwnLeaveRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Validates <see cref="CancelOwnLeaveRequestCommand"/>.</summary>
public sealed class CancelOwnLeaveRequestCommandValidator : AbstractValidator<CancelOwnLeaveRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelOwnLeaveRequestCommandValidator"/> class.</summary>
    public CancelOwnLeaveRequestCommandValidator()
    {
        this.Check<CancelOwnLeaveRequestCommand>((command, failures) =>
        {
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 1000);
            if (command.Reason.Or(fallback: null) is { Length: < 3 })
            {
                ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
            }
        });
    }
}
