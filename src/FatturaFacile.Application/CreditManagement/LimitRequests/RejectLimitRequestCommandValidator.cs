// <copyright file="RejectLimitRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Validates <see cref="RejectLimitRequestCommand"/>.</summary>
public sealed class RejectLimitRequestCommandValidator : AbstractValidator<RejectLimitRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectLimitRequestCommandValidator"/> class.</summary>
    public RejectLimitRequestCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "decision_note", command.DecisionNote, Presence.Required, 2000));
    }
}
