// <copyright file="ListReconciliationExceptionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates <see cref="ListReconciliationExceptionsQuery"/>: the common filters and a known exception code.
/// </summary>
public sealed class ListReconciliationExceptionsQueryValidator : ReconciliationLineFiltersValidator<ListReconciliationExceptionsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListReconciliationExceptionsQueryValidator"/> class.
    /// </summary>
    /// <param name="statements">The statement repository.</param>
    public ListReconciliationExceptionsQueryValidator(IRepository<BankStatement> statements)
        : base(statements)
    {
        _ = When(q => q.Code is not null, () =>
            RuleFor(q => q.Code)
                .Must(value => BankingVocabulary.ExceptionCodes.Contains(value, StringComparer.Ordinal))
                .WithMessage("The selected code is invalid.")
                .OverridePropertyName("code"));
    }
}
