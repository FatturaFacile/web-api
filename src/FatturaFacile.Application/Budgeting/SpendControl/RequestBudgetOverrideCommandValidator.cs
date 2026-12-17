// <copyright file="RequestBudgetOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="RequestBudgetOverrideCommand"/>.</summary>
public sealed class RequestBudgetOverrideCommandValidator : AbstractValidator<RequestBudgetOverrideCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestBudgetOverrideCommandValidator"/> class.</summary>
    public RequestBudgetOverrideCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "scope", command.Scope, Presence.Optional, BudgetOverrideScopes.All);
            var document = string.Equals(command.Scope.Value ?? BudgetOverrideScopes.Document, BudgetOverrideScopes.Document, StringComparison.Ordinal);
            var source = document ? Presence.Required : Presence.Optional;
            ContractRules.OneOf(failures, "source_type", command.SourceType, source, BudgetSourceTypes.All);
            _ = ContractRules.Filled(failures, "source_id", command.SourceId, source);
            ContractRules.Text(failures, "source_number", command.SourceNumber, Presence.Optional, 60);
            ContractRules.Amount(failures, "requested_amount", command.RequestedAmount, Presence.Required, 0.01m, 9_999_999_999_999m);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 2000);
            if (command.Reason.Value is { Length: > 0 and < 5 })
            {
                ContractRules.Add(failures, "reason", "The reason field must be at least 5 characters.");
            }
        });
    }
}
