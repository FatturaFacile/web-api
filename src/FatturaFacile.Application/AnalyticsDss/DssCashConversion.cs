// <copyright file="DssCashConversion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Computes the cash conversion cycle from closing balances and the movements of the period.</summary>
public static class DssCashConversion
{
    /// <summary>Computes the figures; no capital expenditure is deducted from the free cash flow.</summary>
    /// <param name="balances">The closing balances.</param>
    /// <param name="period">The movements of the period.</param>
    /// <param name="days">The days of the period.</param>
    /// <returns>The figures.</returns>
    public static DssWorkingCapitalDto Calculate(DssMovements balances, DssMovements period, int days)
    {
        ArgumentNullException.ThrowIfNull(balances);
        ArgumentNullException.ThrowIfNull(period);
        var length = Math.Max(days, 1);
        var dso = period.Revenue > 0m ? balances.Receivable / period.Revenue * length : 0m;
        var dio = period.Cogs > 0m ? balances.Inventory / period.Cogs * length : 0m;
        var dpo = period.Cogs > 0m ? balances.Payable / period.Cogs * length : 0m;
        var assets = balances.Cash + balances.Receivable + balances.Inventory;
        var burn = period.Cash < 0m ? Math.Abs(period.Cash) / length * 30m : 0m;

        return new DssWorkingCapitalDto
        {
            DsoDays = Round(dso, 2),
            DioDays = Round(dio, 2),
            DpoDays = Round(dpo, 2),
            CccDays = Round(dio + dso - dpo, 2),
            WorkingCapital = Round(assets - balances.Payable, 4),
            WorkingCapitalRatio = balances.Payable > 0m ? Round(assets / balances.Payable, 4) : null,
            FreeCashFlow = period.Cash,
            FreeCashFlowYieldPct = period.Revenue > 0m ? Round(period.Cash / period.Revenue * 100m, 2) : null,
            BurnRateMonthly = Round(burn, 4),
            RunwayMonths = burn > 0m ? Round(balances.Cash / burn, 2) : null,
        };
    }

    private static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
