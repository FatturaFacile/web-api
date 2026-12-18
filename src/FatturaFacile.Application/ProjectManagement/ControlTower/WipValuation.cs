// <copyright file="WipValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>
/// Values the work in progress of a contract under the Swiss (Swiss GAAP FER 22, articles 959c and 960a CO) or the Italian
/// (OIC 23, articles 92 and 93 TUIR) standard: the percentage of completion is the actual cost over the estimate at
/// completion; the difference between the recognized revenue and the amount invoiced is an asset or a liability; a contract
/// whose estimate at completion exceeds its revenue carries a provision for the foreseeable loss. This is a preview of the
/// bookkeeping, not a certified valuation.
/// </summary>
public static class WipValuation
{
    /// <summary>The Swiss standard.</summary>
    public const string SwissFer22 = "CH_FER_22";

    /// <summary>The Italian standard, cost to cost (contracts beyond a year).</summary>
    public const string ItalianArt93 = "IT_OIC_23_ART_93";

    /// <summary>The Italian standard, at cost (contracts within a year).</summary>
    public const string ItalianArt92 = "IT_OIC_23_ART_92";

    /// <summary>Values a contract under the standard of a country: Switzerland, else Italy.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="input">The figures.</param>
    /// <returns>The valuation.</returns>
    public static WipResult Calculate(string country, WipInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return string.Equals(country, "CH", StringComparison.OrdinalIgnoreCase) ? Swiss(input) : Italian(input);
    }

    private static decimal PocPercent(decimal actual, decimal eac) => eac > 0m ? Math.Min(100m, FinancialEvm.Round(actual / eac * 100m)) : 0m;

    private static decimal AtCompletion(decimal poc, decimal revenue, decimal actual) => poc >= 100m ? revenue : actual;

    private static (decimal Asset, decimal Liability) Delta(decimal recognized, decimal billed)
    {
        var delta = FinancialEvm.Round(recognized - billed);
        return (delta > 0m ? delta : 0m, delta < 0m ? Math.Abs(delta) : 0m);
    }

    private static WipResult Swiss(WipInput input)
    {
        var revenue = Math.Max(0m, input.ContractedRevenue);
        var actual = Math.Max(0m, input.ActualCost);
        var eac = Math.Max(0m, input.Eac);
        var billed = Math.Max(0m, input.BilledToDate);
        var poc = PocPercent(actual, eac);
        var recognized = string.Equals(input.Method, PrjLedgerVocabulary.PocCostToCost, StringComparison.Ordinal)
            ? FinancialEvm.Round(revenue * (poc / 100m))
            : AtCompletion(poc, revenue, actual);
        var (asset, liability) = Delta(recognized, billed);
        var loss = eac > revenue ? FinancialEvm.Round(eac - revenue) : 0m;
        var lines = new List<WipJournalLine>();
        if (asset > 0m)
        {
            lines.Add(new WipJournalLine("1280", "Nicht fakturierte Dienstleistungen / Angefangene Arbeiten (Art. 959c CO)", asset, 0m, "Swiss GAAP FER 22 Accrued WIP Asset"));
            lines.Add(new WipJournalLine("3400", "Bestandesänderungen angefangene Arbeiten", 0m, asset, "Swiss GAAP FER 22 WIP Revenue Recognition"));
        }

        if (liability > 0m)
        {
            lines.Add(new WipJournalLine("3400", "Erlösminderung / Abgrenzung Vorauszahlungen", liability, 0m, "Swiss GAAP FER 22 Deferred Revenue Adjustment"));
            lines.Add(new WipJournalLine("2300", "Passive Rechnungsabgrenzung / Anzahlungen Kunden", 0m, liability, "Swiss GAAP FER 22 Overbilling Liability"));
        }

        if (loss > 0m)
        {
            lines.Add(new WipJournalLine("4900", "Rückstellungen für drohende Verluste aus Aufträgen", loss, 0m, "Swiss GAAP FER 22 / Art. 960a CO Onerous Contract Loss"));
            lines.Add(new WipJournalLine("2330", "Rückstellungen für Verluste aus laufenden Aufträgen", 0m, loss, "Onerous Contract Loss Provision"));
        }

        var schedule = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["jurisdiction"] = "CH",
            ["standard"] = "Swiss GAAP FER 22 / Art. 959c & 960a CO",
            ["method"] = input.Method,
            ["as_of_date"] = input.AsOfDate,
            ["contracted_revenue"] = revenue,
            ["actual_cost"] = actual,
            ["eac"] = eac,
            ["poc_pct"] = poc,
            ["recognized_revenue"] = recognized,
            ["billed_to_date"] = billed,
            ["accrued_wip_asset"] = asset,
            ["deferred_revenue_liability"] = liability,
            ["onerous_loss_provision"] = loss,
        };
        return new WipResult(SwissFer22, poc, recognized, asset, liability, loss, lines, schedule);
    }

    private static WipResult Italian(WipInput input)
    {
        var revenue = Math.Max(0m, input.ContractedRevenue);
        var actual = Math.Max(0m, input.ActualCost);
        var eac = Math.Max(0m, input.Eac);
        var billed = Math.Max(0m, input.BilledToDate);
        var poc = PocPercent(actual, eac);
        var costToCost = input.IsUltraAnnual || string.Equals(input.Method, PrjLedgerVocabulary.PocCostToCost, StringComparison.Ordinal);
        var standard = costToCost ? ItalianArt93 : ItalianArt92;
        var recognized = costToCost ? FinancialEvm.Round(revenue * (poc / 100m)) : actual;
        var (asset, liability) = Delta(recognized, billed);
        var loss = eac > revenue ? FinancialEvm.Round(eac - revenue) : 0m;
        var lines = new List<WipJournalLine>();
        if (asset > 0m)
        {
            lines.Add(new WipJournalLine(
                costToCost ? "1310" : "1300",
                costToCost ? "Lavori in corso su ordinazione / Fatture da emettere (OIC 23 Art. 93 TUIR)" : "Rimanenze Lavori in Corso su Ordinazione (OIC 23 Art. 92 TUIR)",
                asset,
                0m,
                "OIC 23 Rimanenze / WIP Asset"));
            lines.Add(new WipJournalLine("4110", "Variazione lavori in corso su ordinazione (A3 CE)", 0m, asset, "OIC 23 WIP Revenue Recognition"));
        }

        if (liability > 0m)
        {
            lines.Add(new WipJournalLine("4110", "Rettifica ricavi / Anticipi da clienti", liability, 0m, "OIC 23 Anticipi / Overbilling"));
            lines.Add(new WipJournalLine("2410", "Acconti da clienti su lavori in corso (D6 SP)", 0m, liability, "OIC 23 Client Advances Liability"));
        }

        if (loss > 0m)
        {
            lines.Add(new WipJournalLine("5810", "Accantonamento per perdite prevedibili su commesse (B12 CE)", loss, 0m, "OIC 23 Fondo Oneri per Perdite Prevedibili"));
            lines.Add(new WipJournalLine("2610", "Fondo oneri per perdite prevedibili su commesse (B4 SP)", 0m, loss, "OIC 23 Onerous Contract Loss Provision"));
        }

        var schedule = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["jurisdiction"] = "IT",
            ["document_title"] = "Prospetto Fiscale di Commessa (Modello Redditi)",
            ["standard"] = standard,
            ["tuir_article"] = costToCost ? "Art. 93 TUIR (Ultra-annuale Cost-to-Cost)" : "Art. 92 TUIR (Infra-annuale al costo)",
            ["as_of_date"] = input.AsOfDate,
            ["corrispettivi_pattuiti"] = revenue,
            ["costi_sostenuti"] = actual,
            ["costi_totali_stimati_eac"] = eac,
            ["percentuale_avanzamento_poc"] = poc,
            ["valore_rimanenze_oic23"] = asset,
            ["anticipi_fatturati"] = liability,
            ["fondo_perdite_prevedibili"] = loss,
        };
        return new WipResult(standard, poc, recognized, asset, liability, loss, lines, schedule);
    }
}
