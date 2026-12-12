// <copyright file="PortfolioPostingPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The lines of the events of an effect (Laravel "PortfolioPostingPlanner"); lines without an amount are dropped.
/// </summary>
public static class PortfolioPostingPlanner
{
    /// <summary>The receivables control account.</summary>
    public const string Receivable = "receivable";

    /// <summary>The payables control account.</summary>
    public const string Payable = "payable";

    /// <summary>The bank account.</summary>
    public const string Bank = "bank";

    /// <summary>Endorsement: the supplier debt closes against the effect, with the contingent liability of the endorser.</summary>
    /// <param name="effect">The effect.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> Endorsement(PortfolioEffect effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return Clean(
        [
            Debit(Payable, effect.Amount, "Chiusura debiti vs fornitori per girata"),
            Credit(OnHand(effect), effect.Amount, "Girata effetto " + effect.EffectNumber),
            .. Risk(PortfolioAccountRoles.RiskEndorsed, PortfolioAccountRoles.RiskEndorsedCounter, effect.Amount, close: false),
        ]);
    }

    /// <summary>The endorsed effect is collected by the supplier: only the contingent liability closes.</summary>
    /// <param name="effect">The effect.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> EndorsedCollected(PortfolioEffect effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return Clean(Risk(PortfolioAccountRoles.RiskEndorsed, PortfolioAccountRoles.RiskEndorsedCounter, effect.Amount, close: true));
    }

    /// <summary>Collection of an effect in the vault, or payment of a payable bill.</summary>
    /// <param name="effect">The effect.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> DirectSettlement(PortfolioEffect effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return Clean(IsReceivable(effect)
            ? [Debit(Bank, effect.Amount, "Incasso effetto " + effect.EffectNumber), Credit(OnHand(effect), effect.Amount, "Chiusura effetto in portafoglio")]
            : [Debit(PortfolioAccountRoles.PayableBills, effect.Amount, "Pagamento cambiale passiva " + effect.EffectNumber), Credit(Bank, effect.Amount, "Addebito banca")]);
    }

    /// <summary>Money received after an unpaid or a protest.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="amount">The nominal plus the charged costs.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> Recovery(PortfolioEffect effect, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(effect);
        return Clean(IsReceivable(effect)
            ? [Debit(Bank, amount, "Incasso credito riaperto"), Credit(Receivable, amount, "Crediti vs clienti")]
            : [Debit(PortfolioAccountRoles.PayableBills, effect.Amount, "Pagamento cambiale passiva protestata"), Credit(Bank, effect.Amount, "Addebito banca")]);
    }

    /// <summary>Renewal: the original closes, the deferral interest accrues, the payment on account is booked and the new bill takes the rest.</summary>
    /// <param name="original">The renewed effect.</param>
    /// <param name="successor">The new effect.</param>
    /// <param name="interest">The deferral interest.</param>
    /// <param name="payment">The payment on account.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> Renewal(PortfolioEffect original, PortfolioEffect successor, decimal interest, decimal payment)
    {
        ArgumentNullException.ThrowIfNull(original);
        ArgumentNullException.ThrowIfNull(successor);
        var nominal = original.Amount;
        if (!IsReceivable(original))
        {
            return Clean(
            [
                Debit(PortfolioAccountRoles.PayableBills, nominal, "Chiusura cambiale passiva rinnovata " + original.EffectNumber),
                Credit(Payable, nominal, "Riapertura debiti per rinnovo"),
                Debit(PortfolioAccountRoles.DeferralCost, interest, "Interessi passivi di dilazione"),
                Credit(Payable, interest, "Interessi di dilazione"),
                Debit(Payable, payment, "Acconto pagato al rinnovo"),
                Credit(Bank, payment, "Addebito banca per acconto"),
                Debit(Payable, successor.Amount, "Nuova cambiale passiva a saldo"),
                Credit(PortfolioAccountRoles.PayableBills, successor.Amount, "Nuova cambiale passiva " + successor.EffectNumber),
            ]);
        }

        List<PortfolioLine> lines = [];
        if (string.Equals(original.Status, EffectStatuses.InPortfolio, StringComparison.Ordinal))
        {
            lines.Add(Debit(Receivable, nominal, "Riapertura crediti per rinnovo"));
            lines.Add(Credit(OnHand(original), nominal, "Chiusura effetto rinnovato " + original.EffectNumber));
        }

        lines.AddRange(
        [
            Debit(Receivable, interest, "Interessi di dilazione"),
            Credit(PortfolioAccountRoles.DeferralIncome, interest, "Interessi attivi di dilazione (esenti IVA, Art. 10 DPR 633/72)"),
            Debit(Bank, payment, "Acconto incassato al rinnovo"),
            Credit(Receivable, payment, "Acconto al rinnovo"),
            Debit(OnHand(successor), successor.Amount, "Nuovo effetto " + successor.EffectNumber),
            Credit(Receivable, successor.Amount, "Nuovo effetto a saldo"),
        ]);
        return Clean(lines);
    }

    /// <summary>
    /// The presentation of a list. Discount: the net reaches the bank and interest and commissions are expensed. SBF: the effects
    /// move to the SBF account and the advance reaches the bank. After collection: the effects move to their account. Cheque
    /// deposit: the cheques move to the deposited account. Discount and SBF also record the contingent liability.
    /// </summary>
    /// <param name="listType">The list type.</param>
    /// <param name="bills">The nominal of the bills.</param>
    /// <param name="checks">The nominal of the cheques.</param>
    /// <param name="totals">The totals of the list.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> Presentation(string listType, decimal bills, decimal checks, ListTotals totals)
    {
        ArgumentNullException.ThrowIfNull(totals);
        var nominal = bills + checks;
        PortfolioLine[] Release(string description) =>
        [
            Credit(PortfolioAccountRoles.BillsInPortfolio, bills, description),
            Credit(PortfolioAccountRoles.ChecksOnHand, checks, description),
        ];
        var risk = Risk(PortfolioAccountRoles.RiskDiscounted, PortfolioAccountRoles.RiskDiscountedCounter, nominal, close: false);
        return Clean(listType switch
        {
            ListTypes.Discount =>
            [
                Debit(Bank, totals.Net, "Netto ricavo sconto effetti"),
                Debit(PortfolioAccountRoles.DiscountInterest, totals.Interest, "Interessi passivi di sconto"),
                Debit(PortfolioAccountRoles.BankFees, totals.Commission, "Commissioni di incasso"),
                .. Release("Effetti scontati"),
                .. risk,
            ],
            ListTypes.SubjectToCollection =>
            [
                Debit(PortfolioAccountRoles.BillsSbf, nominal, "Effetti presentati SBF"),
                .. Release("Effetti presentati SBF"),
                Debit(Bank, totals.Net, "Anticipo SBF accreditato (al netto di interessi e commissioni)"),
                Debit(PortfolioAccountRoles.DiscountInterest, totals.Interest, "Interessi passivi su anticipo SBF"),
                Debit(PortfolioAccountRoles.BankFees, totals.Commission, "Commissioni di incasso"),
                Credit(PortfolioAccountRoles.SbfAdvances, totals.Exposure, "Banca c/ anticipi effetti"),
                .. risk,
            ],
            ListTypes.AfterCollection =>
            [
                Debit(PortfolioAccountRoles.BillsAfterCollection, nominal, "Effetti presentati al dopo incasso"),
                .. Release("Effetti al dopo incasso"),
            ],
            _ =>
            [
                Debit(PortfolioAccountRoles.ChecksDeposited, nominal, "Assegni versati in banca"),
                .. Release("Assegni versati"),
                Debit(PortfolioAccountRoles.BankFees, totals.Commission, "Commissioni di versamento"),
                Credit(Bank, totals.Commission, "Commissioni di versamento"),
            ],
        });
    }

    /// <summary>The maturity of the settled items of a list: the transitory accounts close and the money reaches the bank.</summary>
    /// <param name="listType">The list type.</param>
    /// <param name="nominal">The nominal collected.</param>
    /// <param name="exposure">The advance closed.</param>
    /// <param name="commission">The commissions of the items.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> ListSettlement(string listType, decimal nominal, decimal exposure, decimal commission)
    {
        var risk = Risk(PortfolioAccountRoles.RiskDiscounted, PortfolioAccountRoles.RiskDiscountedCounter, nominal, close: true);
        return Clean(listType switch
        {
            ListTypes.Discount => risk,
            ListTypes.SubjectToCollection =>
            [
                Debit(PortfolioAccountRoles.SbfAdvances, exposure, "Chiusura anticipi SBF"),
                Debit(Bank, nominal - exposure, "Saldo incasso effetti SBF"),
                Credit(PortfolioAccountRoles.BillsSbf, nominal, "Effetti presentati SBF"),
                .. risk,
            ],
            ListTypes.AfterCollection =>
            [
                Debit(Bank, nominal - commission, "Incasso effetti al dopo incasso"),
                Debit(PortfolioAccountRoles.BankFees, commission, "Commissioni di incasso"),
                Credit(PortfolioAccountRoles.BillsAfterCollection, nominal, "Effetti al dopo incasso"),
            ],
            _ =>
            [
                Debit(Bank, nominal, "Accredito assegni al valore"),
                Credit(PortfolioAccountRoles.ChecksDeposited, nominal, "Assegni versati"),
            ],
        });
    }

    /// <summary>
    /// Recall, unpaid or protest: the receivable of the customer opens again for the nominal, the fees (outside VAT, Art. 15 DPR 633/72)
    /// and the default interest; the credit side follows where the effect was. A payable bill protested costs the fees and the interest.
    /// </summary>
    /// <param name="effect">The effect, still in the status it comes back from.</param>
    /// <param name="bankFees">The bank fees.</param>
    /// <param name="protestFees">The protest fees.</param>
    /// <param name="interest">The default interest.</param>
    /// <param name="contingentRecorded">Whether the endorsement recorded the contingent liability.</param>
    /// <param name="advance">The SBF advance the bank takes back.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<PortfolioLine> Returned(PortfolioEffect effect, decimal bankFees, decimal protestFees, decimal interest, bool contingentRecorded, decimal advance = 0m)
    {
        ArgumentNullException.ThrowIfNull(effect);
        var outlays = bankFees + protestFees;
        if (!IsReceivable(effect))
        {
            return Clean(
            [
                Debit(PortfolioAccountRoles.BankFees, outlays, "Spese di protesto cambiale passiva"),
                Debit(PortfolioAccountRoles.DeferralCost, interest, "Interessi di mora passivi"),
                Credit(Bank, outlays + interest, "Addebito banca"),
            ]);
        }

        var lines = Reopening(effect, contingentRecorded, advance);
        var viaSupplier = string.Equals(effect.Status, EffectStatuses.Endorsed, StringComparison.Ordinal);
        lines.AddRange(
        [
            Debit(Receivable, outlays, "Spese bancarie e di protesto da riaddebitare (fuori campo IVA, Art. 15 DPR 633/72)"),
            Credit(viaSupplier ? Payable : Bank, outlays, "Spese anticipate per conto del cliente"),
            Debit(Receivable, interest, "Interessi di mora"),
            Credit(PortfolioAccountRoles.DefaultInterestIncome, interest, "Interessi di mora attivi"),
        ]);
        return Clean(lines);
    }

    private static List<PortfolioLine> Reopening(PortfolioEffect effect, bool contingentRecorded, decimal advance)
    {
        var nominal = effect.Amount;
        if (string.Equals(effect.Status, EffectStatuses.Unpaid, StringComparison.Ordinal))
        {
            return [];
        }

        List<PortfolioLine> lines = [Debit(Receivable, nominal, "Insoluto o richiamo: riapertura credito vs cliente")];
        var discountRisk = Risk(PortfolioAccountRoles.RiskDiscounted, PortfolioAccountRoles.RiskDiscountedCounter, nominal, close: true);
        switch (effect.Status)
        {
            case EffectStatuses.Endorsed:
                lines.Add(Credit(Payable, nominal, "Debito vs fornitore per effetto girato tornato"));
                if (contingentRecorded)
                {
                    lines.AddRange(Risk(PortfolioAccountRoles.RiskEndorsed, PortfolioAccountRoles.RiskEndorsedCounter, nominal, close: true));
                }

                break;
            case EffectStatuses.Discounted:
                lines.Add(Credit(Bank, nominal, "Addebito banca per effetto scontato non pagato"));
                lines.AddRange(discountRisk);
                break;
            case EffectStatuses.SubjectToCollection:
                lines.Add(Credit(PortfolioAccountRoles.BillsSbf, nominal, "Storno effetti presentati SBF"));
                lines.Add(Debit(PortfolioAccountRoles.SbfAdvances, advance, "Storno anticipo SBF"));
                lines.Add(Credit(Bank, advance, "Addebito banca per anticipo restituito"));
                lines.AddRange(discountRisk);
                break;
            case EffectStatuses.AfterCollection:
                lines.Add(Credit(PortfolioAccountRoles.BillsAfterCollection, nominal, "Storno effetti al dopo incasso"));
                break;
            default:
                lines.Add(Credit(PortfolioAccountRoles.ChecksDeposited, nominal, "Storno assegni versati"));
                break;
        }

        return lines;
    }

    private static bool IsReceivable(PortfolioEffect effect) => string.Equals(effect.Direction, EffectDirections.Receivable, StringComparison.Ordinal);

    private static string OnHand(PortfolioEffect effect) =>
        EffectTypes.IsCheck(effect.EffectType) ? PortfolioAccountRoles.ChecksOnHand : PortfolioAccountRoles.BillsInPortfolio;

    private static IEnumerable<PortfolioLine> Risk(string memo, string counter, decimal amount, bool close) => close
        ? [Debit(counter, amount, "Chiusura conti d'ordine"), Credit(memo, amount, "Chiusura rischi")]
        : [Debit(memo, amount, "Rischi per effetti ceduti"), Credit(counter, amount, "Conti d'ordine effetti ceduti")];

    private static IReadOnlyList<PortfolioLine> Clean(IEnumerable<PortfolioLine> lines) => [.. lines.Where(l => l.Debit > 0m || l.Credit > 0m)];

    private static PortfolioLine Debit(string account, decimal amount, string description) => new(account, amount, 0m, description);

    private static PortfolioLine Credit(string account, decimal amount, string description) => new(account, 0m, amount, description);
}
