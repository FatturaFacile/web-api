// <copyright file="ResolvePromiseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Validates <see cref="ResolvePromiseCommand"/> (Laravel "ResolvePromiseRequest").</summary>
public sealed class ResolvePromiseCommandValidator : AbstractValidator<ResolvePromiseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolvePromiseCommandValidator"/> class.</summary>
    public ResolvePromiseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "outcome", command.Outcome, Presence.Required, CreditPromiseStatuses.Outcomes);
            ContractRules.Amount(failures, "paid_amount", command.PaidAmount, Presence.Optional, 0m, CreatePromiseCommandValidator.MaxAmount);
        });
    }
}
