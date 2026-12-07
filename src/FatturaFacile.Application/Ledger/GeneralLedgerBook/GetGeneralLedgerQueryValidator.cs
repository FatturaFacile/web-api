// <copyright file="GetGeneralLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Validates <see cref="GetGeneralLedgerQuery"/>: the shared filters, the page from 1 and the page size from 1 to 500.
/// </summary>
public sealed class GetGeneralLedgerQueryValidator : GeneralLedgerFilterValidator<GetGeneralLedgerQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetGeneralLedgerQueryValidator"/> class.
    /// </summary>
    public GetGeneralLedgerQueryValidator()
    {
        _ = RuleFor(q => q.Page)
            .Must(page => page >= 1)
            .When(q => q.Page is not null)
            .WithMessage("The page field must be at least 1.")
            .OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage)
            .Must(size => size >= 1)
            .When(q => q.PerPage is not null)
            .WithMessage("The per page field must be at least 1.")
            .OverridePropertyName("per_page");
        _ = RuleFor(q => q.PerPage)
            .Must(size => size <= GeneralLedgerPresenter.MaxPerPage)
            .When(q => q.PerPage is not null)
            .WithMessage("The per page field must not be greater than 500.")
            .OverridePropertyName("per_page");
    }
}
