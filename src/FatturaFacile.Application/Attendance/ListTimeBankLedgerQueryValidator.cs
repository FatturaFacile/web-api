// <copyright file="ListTimeBankLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ListTimeBankLedgerQuery"/>.</summary>
public sealed class ListTimeBankLedgerQueryValidator : AbstractValidator<ListTimeBankLedgerQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTimeBankLedgerQueryValidator"/> class.</summary>
    public ListTimeBankLedgerQueryValidator()
    {
        this.Check<ListTimeBankLedgerQuery>((query, failures) =>
        {
            if (query.Bucket is { } bucket && !AttBuckets.All.Contains(bucket, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "bucket", "The selected bucket is invalid.");
            }

            if (query.Type is { } type && !AttTransactionTypes.All.Contains(type, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "type", "The selected type is invalid.");
            }

            if (query.From is { } from && query.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
