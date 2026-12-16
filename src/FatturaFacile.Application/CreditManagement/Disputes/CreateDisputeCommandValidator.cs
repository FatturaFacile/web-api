// <copyright file="CreateDisputeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.CreditManagement.Promises;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Disputes;

/// <summary>Validates <see cref="CreateDisputeCommand"/> (Laravel "DisputeRequest").</summary>
public sealed class CreateDisputeCommandValidator : AbstractValidator<CreateDisputeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDisputeCommandValidator"/> class.</summary>
    public CreateDisputeCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            ContractRules.Amount(failures, "disputed_amount", command.DisputedAmount, Presence.Required, 0m, CreatePromiseCommandValidator.MaxAmount, minExclusive: true);
            ContractRules.OneOf(failures, "reason_code", command.ReasonCode, Presence.Required, CreditDisputeStatuses.ReasonCodes);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 2000);
        });
    }
}
