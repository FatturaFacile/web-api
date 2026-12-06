// <copyright file="FiscalCalendarRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The repositories of the fiscal calendar that the closing services share.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="locks">The period lock repository.</param>
/// <param name="runs">The closing run repository.</param>
/// <param name="stages">The recorded year-end stage repository.</param>
public sealed class FiscalCalendarRepositories(
    IRepository<FiscalYear> years,
    IRepository<FiscalPeriod> periods,
    IRepository<PeriodLock> locks,
    IRepository<FinancialClosingRun> runs,
    IRepository<YearEndClosingStage> stages)
{
    /// <summary>
    /// Gets the fiscal year repository.
    /// </summary>
    public IRepository<FiscalYear> Years { get; } = years;

    /// <summary>
    /// Gets the fiscal period repository.
    /// </summary>
    public IRepository<FiscalPeriod> Periods { get; } = periods;

    /// <summary>
    /// Gets the period lock repository.
    /// </summary>
    public IRepository<PeriodLock> Locks { get; } = locks;

    /// <summary>
    /// Gets the closing run repository.
    /// </summary>
    public IRepository<FinancialClosingRun> Runs { get; } = runs;

    /// <summary>
    /// Gets the recorded year-end stage repository.
    /// </summary>
    public IRepository<YearEndClosingStage> Stages { get; } = stages;
}
