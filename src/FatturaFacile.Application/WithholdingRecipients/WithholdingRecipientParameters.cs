// <copyright file="WithholdingRecipientParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>
/// Statutory parameters of the calculators (Laravel "config/withholding_recipients.php"). Rates are percentages; amounts are in the
/// currency of the recipient. Reference values to be reviewed every January.
/// </summary>
public static class WithholdingRecipientParameters
{
    /// <summary>The withholding rate of agents' commissions.</summary>
    public const decimal AgentWithholdingRate = 23m;

    /// <summary>The share of the commission that is taxed.</summary>
    public const decimal AgentBasePercent = 50m;

    /// <summary>The taxed share with the continuous-use declaration.</summary>
    public const decimal AgentReducedBasePercent = 20m;

    /// <summary>The Enasarco share of the agent and of the company.</summary>
    public const decimal EnasarcoRate = 8.75m;

    /// <summary>The Enasarco ceiling of a single-firm agent.</summary>
    public const decimal EnasarcoMonoCeiling = 46000m;

    /// <summary>The Enasarco ceiling of a multi-firm agent.</summary>
    public const decimal EnasarcoPluriCeiling = 28000m;

    /// <summary>The withholding rate of royalties.</summary>
    public const decimal RoyaltyWithholdingRate = 20m;

    /// <summary>Under this age the larger expense deduction applies.</summary>
    public const int RoyaltyYoungAgeLimit = 35;

    /// <summary>The flat expense deduction of young authors.</summary>
    public const decimal RoyaltyYoungExpensePercent = 40m;

    /// <summary>The standard flat expense deduction of authors.</summary>
    public const decimal RoyaltyStandardExpensePercent = 25m;

    /// <summary>The CU code of the royalty deduction.</summary>
    public const string RoyaltyNonTaxableCode = "22";

    /// <summary>The withholding rate of occasional work.</summary>
    public const decimal OccasionalWithholdingRate = 20m;

    /// <summary>A receipt above this amount carries the revenue stamp.</summary>
    public const decimal StampThreshold = 77.47m;

    /// <summary>The revenue stamp.</summary>
    public const decimal StampAmount = 2m;

    /// <summary>The yearly income above which occasional work pays INPS.</summary>
    public const decimal OccasionalInpsThreshold = 5000m;

    /// <summary>The worker share of the INPS contribution, in percent.</summary>
    public const decimal InpsWorkerShare = 33.3333m;

    /// <summary>The sports income exempt from INPS and IRPEF.</summary>
    public const decimal SportsExemptThreshold = 5000m;

    /// <summary>The sports income above which IRPEF applies.</summary>
    public const decimal SportsIrpefThreshold = 15000m;

    /// <summary>The share of the INPS base of sports work until the reduction ends.</summary>
    public const decimal SportsReducedInpsBasePercent = 50m;

    /// <summary>The last year of the reduced INPS base.</summary>
    public const int SportsReductionUntilYear = 2027;

    /// <summary>The CU code of the sports exemption.</summary>
    public const string SportsNonTaxableCode = "24";

    /// <summary>The AVS / AI / IPG rate, half employee and half employer.</summary>
    public const decimal SwissAvsRate = 10.6m;

    /// <summary>The yearly AVS de minimis wage.</summary>
    public const decimal SwissDeMinimis = 2300m;

    /// <summary>The F24 code of self-employment withholdings.</summary>
    public const string F24SelfEmployedCode = "1040";

    /// <summary>The F24 code of agents' withholdings.</summary>
    public const string F24AgentCode = "1038";

    /// <summary>The F24 code of the INPS Gestione Separata contributions.</summary>
    public const string F24InpsCode = "C10";

    /// <summary>The day of the following month the F24 is due.</summary>
    public const int F24DueDay = 16;

    /// <summary>The certified mail address of the labour inspectorate for the occasional work communications.</summary>
    public const string InlRecipientEmail = "comunicazioni.occasionali@pec.ispettorato.gov.it";

    private static readonly (int From, decimal Rate)[] InpsRates = [(2026, 33.72m), (2025, 33.72m), (2024, 33.72m)];

    /// <summary>Gets the progressive IRPEF brackets; a null upper bound means no limit.</summary>
    public static IReadOnlyList<(decimal? UpTo, decimal Rate)> IrpefBrackets { get; } = [(28000m, 23m), (50000m, 33m), (null, 43m)];

    /// <summary>Gets the FIRR accrual brackets of the yearly commissions.</summary>
    public static IReadOnlyList<(decimal? UpTo, decimal Rate)> FirrBrackets { get; } = [(12500m, 4m), (20000m, 2m), (32000m, 1m), (null, 0m)];

    /// <summary>Gets the Swiss source tax brackets of the daily taxable amount.</summary>
    public static IReadOnlyList<(decimal? UpTo, decimal Rate)> SourceTaxBrackets { get; } = [(200m, 0m), (1000m, 5m), (3000m, 10m), (5000m, 15m), (null, 20m)];

    /// <summary>Gets the federal flat-rate acquisition expenses of a foreign performer.</summary>
    /// <param name="activity">The activity.</param>
    /// <returns>The percentage.</returns>
    public static decimal FlatExpensePercent(string activity) =>
        string.Equals(activity, Domain.WithholdingRecipients.RecipientActivityTypes.Artist, StringComparison.Ordinal) ? 50m : 20m;

    /// <summary>Gets the INPS Gestione Separata rate: the rate of the latest year not after the payment year.</summary>
    /// <param name="year">The payment year.</param>
    /// <returns>The percentage.</returns>
    public static decimal InpsRate(int year)
    {
        foreach (var (from, rate) in InpsRates)
        {
            if (from <= year)
            {
                return rate;
            }
        }

        return InpsRates[^1].Rate;
    }

    /// <summary>Gets the Enasarco ceiling of a mandate.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <returns>The yearly ceiling.</returns>
    public static decimal EnasarcoCeiling(string mandate) =>
        string.Equals(mandate, Domain.WithholdingRecipients.EnasarcoMandates.Pluri, StringComparison.Ordinal) ? EnasarcoPluriCeiling : EnasarcoMonoCeiling;
}
