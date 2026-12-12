// <copyright file="ListPaymentBatchesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Validates <see cref="ListPaymentBatchesQuery"/>: the status, when sent, is one of the statuses, and the bank account is an identifier.
/// </summary>
public sealed class ListPaymentBatchesQueryValidator : AbstractValidator<ListPaymentBatchesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListPaymentBatchesQueryValidator"/> class.
    /// </summary>
    public ListPaymentBatchesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Status) && !PaymentBatchStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }

            if (!string.IsNullOrEmpty(query.BankAccountId) && !Guid.TryParse(query.BankAccountId, out _))
            {
                ContractRules.Add(failures, "bank_account_id", "The bank account id field must be a valid UUID.");
            }
        });
    }
}
