// <copyright file="ListCardTransactionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ListCardTransactionsQuery"/>.</summary>
public sealed class ListCardTransactionsQueryValidator : AbstractValidator<ListCardTransactionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListCardTransactionsQueryValidator"/> class.</summary>
    public ListCardTransactionsQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            if (!string.IsNullOrEmpty(query.Status)
                && !ExpenseReportStatuses.All.Contains(query.Status, StringComparer.Ordinal)
                && !ExpenseReconciliationStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.CardAccountId == Guid.Empty)
            {
                context.AddFailure("card_account_id", "The card account id field must be a valid UUID.");
            }
        });
    }
}
