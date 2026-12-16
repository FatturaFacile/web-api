// <copyright file="CreateLimitRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Validates <see cref="CreateLimitRequestCommand"/>.</summary>
public sealed class CreateLimitRequestCommandValidator : AbstractValidator<CreateLimitRequestCommand>
{
    /// <summary>The highest limit that can be asked or granted.</summary>
    public const decimal MaxLimit = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateLimitRequestCommandValidator"/> class.</summary>
    public CreateLimitRequestCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            ContractRules.Amount(failures, "requested_limit", command.RequestedLimit, Presence.Optional, 0m, MaxLimit);
            ContractRules.Text(failures, "currency", command.Currency, Presence.Optional, 3);
            if (command.Currency.Value is { Length: > 0 and < 3 })
            {
                ContractRules.Add(failures, "currency", "The currency field must be 3 characters.");
            }

            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 2000);
        });
    }
}
