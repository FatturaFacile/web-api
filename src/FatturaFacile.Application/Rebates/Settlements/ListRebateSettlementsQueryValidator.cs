// <copyright file="ListRebateSettlementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Validates <see cref="ListRebateSettlementsQuery"/>: the agreement, when sent, is a UUID.
/// </summary>
public sealed class ListRebateSettlementsQueryValidator : AbstractValidator<ListRebateSettlementsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRebateSettlementsQueryValidator"/> class.
    /// </summary>
    public ListRebateSettlementsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.AgreementId) && !Guid.TryParse(query.AgreementId, out _))
            {
                ContractRules.Add(failures, "agreement_id", "The agreement id field must be a valid UUID.");
            }
        });
    }
}
