// <copyright file="ListTimeBankLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="ListTimeBankLedgerQuery"/>.</summary>
public sealed class ListTimeBankLedgerQueryValidator : AbstractValidator<ListTimeBankLedgerQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTimeBankLedgerQueryValidator"/> class.</summary>
    public ListTimeBankLedgerQueryValidator()
    {
        this.Check<ListTimeBankLedgerQuery>((query, failures) =>
        {
            if (query.From is { } first && query.To is { } last && last < first)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
