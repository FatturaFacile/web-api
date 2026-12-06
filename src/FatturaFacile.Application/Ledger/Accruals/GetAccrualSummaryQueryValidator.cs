// <copyright file="GetAccrualSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Validates <see cref="GetAccrualSummaryQuery"/>: the shared schedule filters.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="accounts">The account repository.</param>
public sealed class GetAccrualSummaryQueryValidator(IRepository<FiscalYear> years, IRepository<LedgerAccount> accounts)
    : AccrualSummaryFiltersValidator<GetAccrualSummaryQuery>(years, accounts);
