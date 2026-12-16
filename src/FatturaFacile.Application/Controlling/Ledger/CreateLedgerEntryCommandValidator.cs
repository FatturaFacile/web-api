// <copyright file="CreateLedgerEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>Validates <see cref="CreateLedgerEntryCommand"/>.</summary>
public sealed class CreateLedgerEntryCommandValidator : AbstractValidator<CreateLedgerEntryCommand>
{
    private const decimal Limit = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateLedgerEntryCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateLedgerEntryCommandValidator(ControllingLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) =>
        {
            if (command.PostingDate.Value is null)
            {
                ContractRules.Add(failures, "posting_date", "The posting date field is required.");
            }

            ContractRules.Text(failures, "account_code", command.AccountCode, Presence.Optional, 40);
            ContractRules.OneOf(failures, "nature_type", command.NatureType, Presence.Required, ControllingContract.Natures);
            ContractRules.Amount(failures, "amount", command.Amount, Presence.Required, -Limit, Limit);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, -Limit, Limit);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 255);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.CostCenterId.Value is { } center && !await lookups.CenterExistsAsync(center, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "cost_center_id", "The selected cost center id is invalid.");
            }

            if (command.JobId.Value is { } job && !await lookups.JobExistsAsync(job, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "job_id", "The selected job id is invalid.");
            }
        });
    }
}
