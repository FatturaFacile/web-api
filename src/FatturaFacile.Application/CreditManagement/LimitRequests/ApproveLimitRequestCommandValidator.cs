// <copyright file="ApproveLimitRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Validates <see cref="ApproveLimitRequestCommand"/>.</summary>
public sealed class ApproveLimitRequestCommandValidator : AbstractValidator<ApproveLimitRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveLimitRequestCommandValidator"/> class.</summary>
    public ApproveLimitRequestCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "approved_limit", command.ApprovedLimit, Presence.Optional, 0m, CreateLimitRequestCommandValidator.MaxLimit);
            ContractRules.Text(failures, "decision_note", command.DecisionNote, Presence.Optional, 2000);
        });
    }
}
