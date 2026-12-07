// <copyright file="ListReconciliationTransactionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="ListReconciliationTransactionsQuery"/>: the common filters and a status of "unmatched", "matched" or "all".
/// </summary>
public sealed class ListReconciliationTransactionsQueryValidator : ReconciliationLineFiltersValidator<ListReconciliationTransactionsQuery>
{
    private static readonly string[] Statuses = [BankingVocabulary.Unmatched, BankingVocabulary.WorklistMatched, BankingVocabulary.WorklistAll];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListReconciliationTransactionsQueryValidator"/> class.
    /// </summary>
    /// <param name="statements">The statement repository.</param>
    public ListReconciliationTransactionsQueryValidator(IRepository<BankStatement> statements)
        : base(statements)
    {
        _ = When(q => q.Status is not null, () =>
            RuleFor(q => q.Status)
                .Must(value => Statuses.Contains(value, StringComparer.Ordinal))
                .WithMessage("The selected status is invalid.")
                .OverridePropertyName("status"));
    }
}
