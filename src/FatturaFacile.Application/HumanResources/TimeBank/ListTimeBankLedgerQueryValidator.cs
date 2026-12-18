// <copyright file="ListTimeBankLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeReports;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="ListTimeBankLedgerQuery"/>.</summary>
public sealed class ListTimeBankLedgerQueryValidator : AbstractValidator<ListTimeBankLedgerQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTimeBankLedgerQueryValidator"/> class.</summary>
    public ListTimeBankLedgerQueryValidator()
    {
        this.Check<ListTimeBankLedgerQuery>((query, failures) => TimePeriodRules.Check(failures, query.From, query.To, limitToYear: false));
    }
}
