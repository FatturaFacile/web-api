// <copyright file="ReconciliationLineFiltersValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates the filters the reconciliation worklists have in common: the direction, an existing statement, a search text of at
/// most 100 characters, the page (an integer from 1) and the page size (an integer from 5 to 100).
/// </summary>
/// <typeparam name="T">The query type.</typeparam>
public abstract class ReconciliationLineFiltersValidator<T> : AbstractValidator<T>
    where T : IReconciliationLineFilters
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReconciliationLineFiltersValidator{T}"/> class.
    /// </summary>
    /// <param name="statements">The statement repository.</param>
    protected ReconciliationLineFiltersValidator(IRepository<BankStatement> statements)
    {
        ArgumentNullException.ThrowIfNull(statements);
        _ = When(q => q.Direction is not null, () =>
            RuleFor(q => q.Direction)
                .Must(BankingVocabulary.IsDirection)
                .WithMessage("The selected direction is invalid.")
                .OverridePropertyName("direction"));

        _ = When(q => q.StatementId is not null, () =>
            RuleFor(q => q.StatementId)
                .Cascade(CascadeMode.Stop)
                .Must(value => Guid.TryParse(value, out _))
                .WithMessage("The statement id field must be a valid UUID.")
                .MustAsync(async (value, cancellationToken) =>
                {
                    var id = Guid.Parse(value!);
                    return await statements.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false);
                })
                .WithMessage("The selected statement id is invalid.")
                .OverridePropertyName("statement_id"));

        _ = When(q => q.Search is not null, () =>
            RuleFor(q => q.Search)
                .MaximumLength(100)
                .WithMessage("The search field must not be greater than 100 characters.")
                .OverridePropertyName("search"));

        _ = When(q => q.Page is not null, () =>
            RuleFor(q => q.Page)
                .Cascade(CascadeMode.Stop)
                .Must(value => ReconciliationLinePager.TryReadInt(value, out _))
                .WithMessage("The page field must be an integer.")
                .Must(value => ReconciliationLinePager.TryReadInt(value, out var page) && page >= 1)
                .WithMessage("The page field must be at least 1.")
                .OverridePropertyName("page"));

        _ = When(q => q.PerPage is not null, () =>
            RuleFor(q => q.PerPage)
                .Cascade(CascadeMode.Stop)
                .Must(value => ReconciliationLinePager.TryReadInt(value, out _))
                .WithMessage("The per page field must be an integer.")
                .Must(value => ReconciliationLinePager.TryReadInt(value, out var perPage) && perPage is >= ReconciliationLinePager.MinPerPage and <= ReconciliationLinePager.MaxPerPage)
                .WithMessage("The per page field must be between 5 and 100.")
                .OverridePropertyName("per_page"));
    }
}
