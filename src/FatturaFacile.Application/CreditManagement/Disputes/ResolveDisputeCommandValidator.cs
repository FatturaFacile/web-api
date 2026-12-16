// <copyright file="ResolveDisputeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.CreditManagement.Promises;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Validates <see cref="ResolveDisputeCommand"/> (Laravel "ResolveDisputeRequest").</summary>
public sealed class ResolveDisputeCommandValidator : AbstractValidator<ResolveDisputeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolveDisputeCommandValidator"/> class.</summary>
    public ResolveDisputeCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "outcome", command.Outcome, Presence.Required, CreditDisputeStatuses.Outcomes);
            ContractRules.Amount(failures, "credited_amount", command.CreditedAmount, Presence.Optional, 0m, CreatePromiseCommandValidator.MaxAmount);
            ContractRules.Text(failures, "resolution_note", command.ResolutionNote, Presence.Optional, 2000);
        });
    }
}
