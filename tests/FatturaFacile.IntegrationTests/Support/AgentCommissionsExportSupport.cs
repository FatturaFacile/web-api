// <copyright file="AgentCommissionsExportSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the year balances and statements that the ENASARCO overview and the exports read; the statements are
/// written by a later slice, so the tests plant them directly.
/// </summary>
public static class AgentCommissionsExportSupport
{
    /// <summary>Seeds the year-to-date balance of an agent.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="agentProfile">The agent profile.</param>
    /// <param name="year">The year.</param>
    /// <returns>A task that completes when the balance is saved.</returns>
    public static Task SeedYearBalanceAsync(this ApiFactory factory, Guid tenant, Guid agentProfile, int year)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var balance = new AgentYearBalance(agentProfile, year)
            {
                CommissionYtd = 40000m,
                EnasarcoBaseYtd = 28000m,
                EnasarcoAgentYtd = 2450m,
                EnasarcoCompanyYtd = 2450m,
                FirrYtd = 1500m,
            };
            balance.AssignTenant(tenant);
            _ = ctx.Add(balance);
            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>
    /// Seeds five statements: two of the first agent in 2026 (one paid, one only approved), one paid of the second agent
    /// in 2026, a draft of a third agent and a paid one of the first agent in 2025.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="first">The first agent profile.</param>
    /// <param name="second">The second agent profile.</param>
    /// <param name="third">The third agent profile.</param>
    /// <returns>A task that completes when the statements are saved.</returns>
    public static Task SeedStatementsAsync(this ApiFactory factory, Guid tenant, Guid first, Guid second, Guid third)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var statements = new[]
            {
                new Statement(first, "ST-2026-0001", PeriodTypes.Quarterly, new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31), "CHF")
                {
                    Status = StatementStatuses.Paid,
                    GrossCommission = 1000m,
                    WithholdingBase = 500m,
                    WithholdingAmount = 115m,
                    EnasarcoBase = 1000m,
                    EnasarcoAgent = 87.5m,
                    EnasarcoCompany = 87.5m,
                    FirrAccrual = 40m,
                    PaidAt = new DateTime(2026, 4, 15, 10, 0, 0, DateTimeKind.Utc),
                },
                new Statement(first, "ST-2026-0002", PeriodTypes.Quarterly, new DateOnly(2026, 4, 1), new DateOnly(2026, 6, 30), "CHF")
                {
                    Status = StatementStatuses.Approved,
                    GrossCommission = 300.5m,
                    WithholdingBase = 150.25m,
                    WithholdingAmount = 34.56m,
                    EnasarcoBase = 300.5m,
                    EnasarcoAgent = 26.29m,
                    EnasarcoCompany = 26.29m,
                    FirrAccrual = 12.02m,
                },
                new Statement(second, "ST-2026-0003", PeriodTypes.Monthly, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), "CHF")
                {
                    Status = StatementStatuses.Paid,
                    GrossCommission = 200m,
                    EnasarcoBase = 200m,
                    EnasarcoAgent = 17.5m,
                    EnasarcoCompany = 17.5m,
                    PaidAt = new DateTime(2026, 2, 3, 0, 0, 0, DateTimeKind.Utc),
                },
                new Statement(third, "ST-2026-0004", PeriodTypes.Monthly, new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28), "CHF")
                {
                    Status = StatementStatuses.Draft,
                    GrossCommission = 5m,
                },
                new Statement(first, "ST-2025-0009", PeriodTypes.Monthly, new DateOnly(2025, 12, 1), new DateOnly(2025, 12, 31), "CHF")
                {
                    Status = StatementStatuses.Paid,
                    GrossCommission = 5m,
                    PaidAt = new DateTime(2025, 12, 31, 23, 59, 59, DateTimeKind.Utc),
                },
            };
            foreach (var statement in statements)
            {
                statement.AssignTenant(tenant);
                _ = ctx.Add(statement);
            }

            _ = await ctx.SaveChangesAsync();
            return 0;
        });
    }
}
