// <copyright file="GetOpenBankingAccountQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Validates <see cref="GetOpenBankingAccountQuery"/>.</summary>
public sealed class GetOpenBankingAccountQueryValidator : AbstractValidator<GetOpenBankingAccountQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetOpenBankingAccountQueryValidator"/> class.</summary>
    public GetOpenBankingAccountQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.From is not null && !Common.IsoDate.TryParse(query.From, out _))
            {
                ContractRules.Add(failures, "from", "The from field must be a valid date.");
            }

            if (query.To is not null && !Common.IsoDate.TryParse(query.To, out _))
            {
                ContractRules.Add(failures, "to", "The to field must be a valid date.");
            }
        });
    }
}
