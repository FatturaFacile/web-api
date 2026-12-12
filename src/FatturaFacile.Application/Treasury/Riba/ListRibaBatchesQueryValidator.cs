// <copyright file="ListRibaBatchesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Validates <see cref="ListRibaBatchesQuery"/>: the status is at most 30 characters and the bank account an identifier.
/// </summary>
public sealed class ListRibaBatchesQueryValidator : AbstractValidator<ListRibaBatchesQuery>
{
    /// <summary>The longest status.</summary>
    public const int StatusMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListRibaBatchesQueryValidator"/> class.
    /// </summary>
    public ListRibaBatchesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.Status is { Length: > StatusMaxLength })
            {
                ContractRules.Add(failures, "status", $"The status field must not be greater than {StatusMaxLength} characters.");
            }

            if (!string.IsNullOrEmpty(query.BankAccountId) && !Guid.TryParse(query.BankAccountId, out _))
            {
                ContractRules.Add(failures, "bank_account_id", "The bank account id field must be a valid UUID.");
            }
        });
    }
}
