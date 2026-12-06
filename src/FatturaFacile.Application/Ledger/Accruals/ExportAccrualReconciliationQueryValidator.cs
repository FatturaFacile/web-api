// <copyright file="ExportAccrualReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Validates <see cref="ExportAccrualReconciliationQuery"/>: the shared schedule filters and the format.
/// </summary>
public sealed class ExportAccrualReconciliationQueryValidator : AccrualSummaryFiltersValidator<ExportAccrualReconciliationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportAccrualReconciliationQueryValidator"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    /// <param name="accounts">The account repository.</param>
    public ExportAccrualReconciliationQueryValidator(IRepository<FiscalYear> years, IRepository<LedgerAccount> accounts)
        : base(years, accounts)
    {
        _ = When(q => q.Format is not null, () =>
            RuleFor(q => q.Format)
                .Must(format => AccrualReconciliationExporter.Formats.Contains(format, StringComparer.Ordinal))
                .WithMessage("The selected format is invalid.")
                .OverridePropertyName("format"));
    }
}
