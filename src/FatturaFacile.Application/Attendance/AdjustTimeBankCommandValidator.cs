// <copyright file="AdjustTimeBankCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="AdjustTimeBankCommand"/>.</summary>
public sealed class AdjustTimeBankCommandValidator : AbstractValidator<AdjustTimeBankCommand>
{
    private const int MaxMinutes = 60000;

    /// <summary>Initializes a new instance of the <see cref="AdjustTimeBankCommandValidator"/> class.</summary>
    public AdjustTimeBankCommandValidator()
    {
        this.Check<AdjustTimeBankCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "bucket", command.Bucket, Presence.Optional, AttBuckets.All);
            ContractRules.OneOf(failures, "type", command.Type, Presence.Optional, AttTransactionTypes.Manual);
            if (ContractRules.Filled(failures, "minutes_delta", command.MinutesDelta, Presence.Required))
            {
                var minutes = command.MinutesDelta.Value!.Value;
                if (minutes == 0)
                {
                    ContractRules.Add(failures, "minutes_delta", "The minutes delta field must not be 0.");
                }
                else if (minutes is < -MaxMinutes or > MaxMinutes)
                {
                    ContractRules.Add(failures, "minutes_delta", "The minutes delta field must be between -60000 and 60000.");
                }
            }

            _ = ContractRules.Filled(failures, "entry_date", command.EntryDate, Presence.Optional);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, 60);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 1000);
            ContractRules.Text(failures, "reference_type", command.ReferenceType, Presence.Optional, 60);
            _ = ContractRules.Filled(failures, "reference_id", command.ReferenceId, Presence.Optional);
        });
    }
}
