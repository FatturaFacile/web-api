<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Modules\BillsPortfolio\Domain\Data\PostingPlan;
use Modules\BillsPortfolio\Domain\Enums\DossierKind;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\PortfolioAccountRole as Role;
use Modules\BillsPortfolio\Domain\Enums\PortfolioListType;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\BillDiscountList;
use Modules\BillsPortfolio\Models\BillDiscountListItem;
use Modules\BillsPortfolio\Models\PortfolioEffect;

/**
 * The Prima Nota of every portfolio event, as a balanced {@see PostingPlan} (zero lines are dropped). The accounts are the roles of {@see Role}: bills
 * and cheques on hand, the transitory accounts of the bank presentations, the payable bills, the interest and fee expenses, the deferral and default
 * interest income, and the memo risk accounts (they offset each other: the contingent liability of the discounted and endorsed effects).
 */
final class PortfolioPostingPlanner
{
    public const string RECEIVABLE = 'receivable';

    public const string PAYABLE = 'payable';

    public const string BANK = 'bank';

    /**
     * Receipt of an effect from the customer (receivable bill or cheque in the vault), or issue of a payable bill to the supplier.
     */
    public function registration(PortfolioEffect $effect, string $date): PostingPlan
    {
        $amount = (string) $effect->amount;

        $lines = $effect->direction === EffectDirection::ATTIVO
            ? [$this->debit($this->onHand($effect), $amount, 'Ritiro effetto '.$effect->effect_number), $this->credit(self::RECEIVABLE, $amount, 'Chiusura crediti vs clienti')]
            : [$this->debit(self::PAYABLE, $amount, 'Chiusura debiti vs fornitori'), $this->credit($this->role(Role::PAYABLE_BILLS), $amount, 'Emissione cambiale passiva '.$effect->effect_number)];

        return $this->forEffect($effect, $date, 'REG', (string) $effect->id, 'Effetto '.$effect->protocol_number.': registrazione', null, $lines);
    }

    /**
     * Endorsement to a supplier: the supplier debt closes against the effect, and the contingent liability of the endorser is recorded when configured.
     */
    public function endorsement(PortfolioEffect $effect, string $date, bool $contingent): PostingPlan
    {
        $amount = (string) $effect->amount;
        $lines = [
            $this->debit(self::PAYABLE, $amount, 'Chiusura debiti vs fornitori per girata'),
            $this->credit($this->onHand($effect), $amount, 'Girata effetto '.$effect->effect_number),
            ...($contingent ? $this->risk(Role::RISK_ENDORSED, Role::RISK_ENDORSED_COUNTER, $amount, false) : []),
        ];

        return $this->forEffect($effect, $date, 'GIR', (string) $effect->id, 'Effetto '.$effect->protocol_number.': girata a fornitore', null, $lines);
    }

    /**
     * The endorsed effect is collected by the supplier: only the contingent liability closes.
     */
    public function endorsedCollected(PortfolioEffect $effect, string $date): PostingPlan
    {
        return $this->forEffect($effect, $date, 'GIC', (string) $effect->id, 'Effetto '.$effect->protocol_number.': girata incassata dal fornitore', null, $this->risk(Role::RISK_ENDORSED, Role::RISK_ENDORSED_COUNTER, (string) $effect->amount, true));
    }

    /**
     * Collection of an effect in the vault at the counter or at the bank account (receivable), payment of a payable bill from the bank account.
     */
    public function directSettlement(PortfolioEffect $effect, string $date, ?string $bankAccountId): PostingPlan
    {
        $amount = (string) $effect->amount;

        $lines = $effect->direction === EffectDirection::ATTIVO
            ? [$this->debit(self::BANK, $amount, 'Incasso effetto '.$effect->effect_number), $this->credit($this->onHand($effect), $amount, 'Chiusura effetto in portafoglio')]
            : [$this->debit($this->role(Role::PAYABLE_BILLS), $amount, 'Pagamento cambiale passiva '.$effect->effect_number), $this->credit(self::BANK, $amount, 'Addebito banca')];

        return $this->forEffect($effect, $date, 'SET', (string) $effect->id, 'Effetto '.$effect->protocol_number.': '.($effect->direction === EffectDirection::ATTIVO ? 'incasso' : 'pagamento'), $bankAccountId, $lines);
    }

    /**
     * Money received after an unpaid or protest: the customer pays the receivable that was reopened (nominal plus the charged costs), or the payable
     * bill protested is paid.
     */
    public function recovery(PortfolioEffect $effect, string $amount, string $date, ?string $bankAccountId): PostingPlan
    {
        $lines = $effect->direction === EffectDirection::ATTIVO
            ? [$this->debit(self::BANK, $amount, 'Incasso credito riaperto'), $this->credit(self::RECEIVABLE, $amount, 'Crediti vs clienti')]
            : [$this->debit($this->role(Role::PAYABLE_BILLS), (string) $effect->amount, 'Pagamento cambiale passiva protestata'), $this->credit(self::BANK, (string) $effect->amount, 'Addebito banca')];

        return $this->forEffect($effect, $date, 'REC', (string) $effect->id, 'Effetto '.$effect->protocol_number.': incasso dopo insoluto o protesto', $bankAccountId, $lines);
    }

    /**
     * Renewal: the original bill is closed (when it was still on hand), the deferral interest accrues, the cash paid on account settles part of the
     * debt and the new bill takes the rest. The customer account is debited by the original and the interest and credited by the payment and the new
     * bill, so it nets to zero (an effect already unpaid or protested has its receivable open: the new bill closes it). Payable bills mirror it on the
     * supplier account.
     */
    public function renewal(PortfolioEffect $original, PortfolioEffect $renewal, string $interest, string $payment, ?string $bankAccountId, string $date): PostingPlan
    {
        $nominal = (string) $original->amount;
        $onPortfolio = $original->status === EffectStatus::IN_PORTAFOGLIO;
        $lines = [];

        if ($original->direction === EffectDirection::ATTIVO) {
            if ($onPortfolio) {
                $lines[] = $this->debit(self::RECEIVABLE, $nominal, 'Riapertura crediti per rinnovo');
                $lines[] = $this->credit($this->onHand($original), $nominal, 'Chiusura effetto rinnovato '.$original->effect_number);
            }

            $lines[] = $this->debit(self::RECEIVABLE, $interest, 'Interessi di dilazione');
            $lines[] = $this->credit($this->role(Role::DEFERRAL_INCOME), $interest, 'Interessi attivi di dilazione (esenti IVA, Art. 10 DPR 633/72)');
            $lines[] = $this->debit(self::BANK, $payment, 'Acconto incassato al rinnovo');
            $lines[] = $this->credit(self::RECEIVABLE, $payment, 'Acconto al rinnovo');
            $lines[] = $this->debit($this->onHand($renewal), (string) $renewal->amount, 'Nuovo effetto '.$renewal->effect_number);
            $lines[] = $this->credit(self::RECEIVABLE, (string) $renewal->amount, 'Nuovo effetto a saldo');
        } else {
            $lines[] = $this->debit($this->role(Role::PAYABLE_BILLS), $nominal, 'Chiusura cambiale passiva rinnovata '.$original->effect_number);
            $lines[] = $this->credit(self::PAYABLE, $nominal, 'Riapertura debiti per rinnovo');
            $lines[] = $this->debit($this->role(Role::DEFERRAL_COST), $interest, 'Interessi passivi di dilazione');
            $lines[] = $this->credit(self::PAYABLE, $interest, 'Interessi di dilazione');
            $lines[] = $this->debit(self::PAYABLE, $payment, 'Acconto pagato al rinnovo');
            $lines[] = $this->credit(self::BANK, $payment, 'Addebito banca per acconto');
            $lines[] = $this->debit(self::PAYABLE, (string) $renewal->amount, 'Nuova cambiale passiva a saldo');
            $lines[] = $this->credit($this->role(Role::PAYABLE_BILLS), (string) $renewal->amount, 'Nuova cambiale passiva '.$renewal->effect_number);
        }

        return $this->forEffect($original, $date, 'REN', (string) $original->id, 'Effetto '.$original->protocol_number.': rinnovo con '.$renewal->protocol_number, $bankAccountId, $lines);
    }

    /**
     * Presentation of a list to the bank. Discount: the net proceeds reach the bank, interest and commissions are expensed, the effects leave the
     * vault. SBF: the effects move to the SBF account and the advance (less interest and commissions) reaches the bank. After collection: the effects
     * move to the after collection account. Cheque deposit: the cheques move to the deposited cheques account (credited at the value date). The
     * discount and SBF presentations also record the contingent liability.
     *
     * @param  iterable<BillDiscountListItem>  $items
     */
    public function presentation(BillDiscountList $list, iterable $items): PostingPlan
    {
        $totals = $this->totals($items);
        $nominal = Money::add($totals['bills'], $totals['checks']);
        $interest = (string) $list->discount_interest_amount;
        $fees = $totals['commission'];
        $lines = [];

        switch ($list->list_type) {
            case PortfolioListType::DISTINTA_SCONTO:
                $lines[] = $this->debit(self::BANK, (string) $list->net_proceeds_amount, 'Netto ricavo sconto effetti');
                $lines[] = $this->debit($this->role(Role::DISCOUNT_INTEREST), $interest, 'Interessi passivi di sconto');
                $lines[] = $this->debit($this->role(Role::BANK_FEES), $fees, 'Commissioni di incasso');
                $lines = [...$lines, ...$this->releaseFromVault($totals, 'Effetti scontati'), ...$this->risk(Role::RISK_DISCOUNTED, Role::RISK_DISCOUNTED_COUNTER, $nominal, false)];
                break;
            case PortfolioListType::DISTINTA_SBF:
                $lines[] = $this->debit($this->role(Role::BILLS_SBF), $nominal, 'Effetti presentati SBF');
                $lines = [...$lines, ...$this->releaseFromVault($totals, 'Effetti presentati SBF')];
                $lines[] = $this->debit(self::BANK, (string) $list->net_proceeds_amount, 'Anticipo SBF accreditato (al netto di interessi e commissioni)');
                $lines[] = $this->debit($this->role(Role::DISCOUNT_INTEREST), $interest, 'Interessi passivi su anticipo SBF');
                $lines[] = $this->debit($this->role(Role::BANK_FEES), $fees, 'Commissioni di incasso');
                $lines[] = $this->credit($this->role(Role::SBF_ADVANCES), (string) $list->bank_exposure_amount, 'Banca c/ anticipi effetti');
                $lines = [...$lines, ...$this->risk(Role::RISK_DISCOUNTED, Role::RISK_DISCOUNTED_COUNTER, $nominal, false)];
                break;
            case PortfolioListType::DISTINTA_DOPO_INCASSO:
                $lines[] = $this->debit($this->role(Role::BILLS_AFTER_COLLECTION), $nominal, 'Effetti presentati al dopo incasso');
                $lines = [...$lines, ...$this->releaseFromVault($totals, 'Effetti al dopo incasso')];
                break;
            case PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI:
                $lines[] = $this->debit($this->role(Role::CHECKS_DEPOSITED), $nominal, 'Assegni versati in banca');
                $lines = [...$lines, ...$this->releaseFromVault($totals, 'Assegni versati')];
                $lines[] = $this->debit($this->role(Role::BANK_FEES), $fees, 'Commissioni di versamento');
                $lines[] = $this->credit(self::BANK, $fees, 'Commissioni di versamento');
                break;
        }

        return $this->forList($list, (string) $list->presentation_date->toDateString(), 'PRE', (string) $list->id, 'Distinta '.$list->list_number.': presentazione', $lines);
    }

    /**
     * Maturity (or value date) of the settled items of a list: the transitory accounts close and the money reaches the bank account.
     *
     * @param  iterable<BillDiscountListItem>  $items
     */
    public function settlement(BillDiscountList $list, iterable $items, string $date): PostingPlan
    {
        $nominal = '0.00';
        $exposure = '0.00';
        $commission = '0.00';

        foreach ($items as $item) {
            $nominal = Money::add($nominal, (string) $item->nominal_amount);
            $exposure = Money::add($exposure, (string) $item->exposure_amount);
            $commission = Money::add($commission, (string) $item->commission_amount);
        }

        $lines = [];

        switch ($list->list_type) {
            case PortfolioListType::DISTINTA_SCONTO:
                $lines = $this->risk(Role::RISK_DISCOUNTED, Role::RISK_DISCOUNTED_COUNTER, $nominal, true);
                break;
            case PortfolioListType::DISTINTA_SBF:
                $lines[] = $this->debit($this->role(Role::SBF_ADVANCES), $exposure, 'Chiusura anticipi SBF');
                $lines[] = $this->debit(self::BANK, Money::sub($nominal, $exposure), 'Saldo incasso effetti SBF');
                $lines[] = $this->credit($this->role(Role::BILLS_SBF), $nominal, 'Effetti presentati SBF');
                $lines = [...$lines, ...$this->risk(Role::RISK_DISCOUNTED, Role::RISK_DISCOUNTED_COUNTER, $nominal, true)];
                break;
            case PortfolioListType::DISTINTA_DOPO_INCASSO:
                $lines[] = $this->debit(self::BANK, Money::sub($nominal, $commission), 'Incasso effetti al dopo incasso');
                $lines[] = $this->debit($this->role(Role::BANK_FEES), $commission, 'Commissioni di incasso');
                $lines[] = $this->credit($this->role(Role::BILLS_AFTER_COLLECTION), $nominal, 'Effetti al dopo incasso');
                break;
            case PortfolioListType::DISTINTA_VERSAMENTO_ASSEGNI:
                $lines[] = $this->debit(self::BANK, $nominal, 'Accredito assegni al valore');
                $lines[] = $this->credit($this->role(Role::CHECKS_DEPOSITED), $nominal, 'Assegni versati');
                break;
        }

        return $this->forList($list, $date, 'SET', $list->id.'-'.$date, 'Distinta '.$list->list_number.': scadenza', $lines);
    }

    /**
     * Recall, unpaid or protest of an effect that left the vault. The receivable of the customer opens again for the nominal, the bank fees, the
     * protest fees (outlays outside VAT, Art. 15 DPR 633/72) and the default interest. The credit side follows where the effect was: the supplier
     * (endorsed), the bank (discounted, advance taken back for SBF), the transitory accounts (after collection, deposited cheques). An effect that is
     * already unpaid and becomes protested only brings the additional costs. A payable bill protested costs the fees and the interest as expenses.
     */
    public function returned(
        PortfolioEffect $effect,
        DossierKind $kind,
        EffectStatus $origin,
        ?BillDiscountListItem $item,
        string $bankFees,
        string $protestFees,
        string $defaultInterest,
        string $date,
        ?string $bankAccountId,
        bool $contingent,
    ): PostingPlan {
        $nominal = (string) $effect->amount;
        $outlays = Money::add($bankFees, $protestFees);
        $bankId = $item !== null ? (string) $item->list()->firstOrFail()->company_bank_account_id : $bankAccountId;
        $sourceId = $effect->id.'-'.$kind->value.'-'.$date;
        $description = 'Effetto '.$effect->protocol_number.': '.$kind->value;

        if ($effect->direction === EffectDirection::PASSIVO) {
            return $this->forEffect($effect, $date, 'PRT', $sourceId, $description, $bankId, [
                $this->debit($this->role(Role::BANK_FEES), $outlays, 'Spese di protesto cambiale passiva'),
                $this->debit($this->role(Role::DEFERRAL_COST), $defaultInterest, 'Interessi di mora passivi'),
                $this->credit(self::BANK, Money::add($outlays, $defaultInterest), 'Addebito banca'),
            ]);
        }

        $lines = [];
        $viaSupplier = $origin === EffectStatus::GIRATO_A_FORNITORE;

        if ($origin !== EffectStatus::INSOLUTO) {
            $lines[] = $this->debit(self::RECEIVABLE, $nominal, 'Insoluto o richiamo: riapertura credito vs cliente');

            switch ($origin) {
                case EffectStatus::GIRATO_A_FORNITORE:
                    $lines[] = $this->credit(self::PAYABLE, $nominal, 'Debito vs fornitore per effetto girato tornato');
                    $lines = [...$lines, ...($contingent ? $this->risk(Role::RISK_ENDORSED, Role::RISK_ENDORSED_COUNTER, $nominal, true) : [])];
                    break;
                case EffectStatus::PRESENTATO_ALLO_SCONTO:
                    $lines[] = $this->credit(self::BANK, $nominal, 'Addebito banca per effetto scontato non pagato');
                    $lines = [...$lines, ...$this->risk(Role::RISK_DISCOUNTED, Role::RISK_DISCOUNTED_COUNTER, $nominal, true)];
                    break;
                case EffectStatus::PRESENTATO_AL_SBF:
                    $advance = $item !== null ? (string) $item->exposure_amount : '0.00';
                    $lines[] = $this->credit($this->role(Role::BILLS_SBF), $nominal, 'Storno effetti presentati SBF');
                    $lines[] = $this->debit($this->role(Role::SBF_ADVANCES), $advance, 'Storno anticipo SBF');
                    $lines[] = $this->credit(self::BANK, $advance, 'Addebito banca per anticipo restituito');
                    $lines = [...$lines, ...$this->risk(Role::RISK_DISCOUNTED, Role::RISK_DISCOUNTED_COUNTER, $nominal, true)];
                    break;
                case EffectStatus::PRESENTATO_AL_DOPO_INCASSO:
                    $lines[] = $this->credit($this->role(Role::BILLS_AFTER_COLLECTION), $nominal, 'Storno effetti al dopo incasso');
                    break;
                case EffectStatus::VERSATO_IN_BANCA:
                    $lines[] = $this->credit($this->role(Role::CHECKS_DEPOSITED), $nominal, 'Storno assegni versati');
                    break;
                default:
                    throw PortfolioException::because('illegal_transition', ['from' => $origin->value, 'to' => $kind->effectStatus()->value]);
            }
        }

        $lines[] = $this->debit(self::RECEIVABLE, $outlays, 'Spese bancarie e di protesto da riaddebitare (fuori campo IVA, Art. 15 DPR 633/72)');
        $lines[] = $this->credit($viaSupplier ? self::PAYABLE : self::BANK, $outlays, 'Spese anticipate per conto del cliente');
        $lines[] = $this->debit(self::RECEIVABLE, $defaultInterest, 'Interessi di mora');
        $lines[] = $this->credit($this->role(Role::DEFAULT_INTEREST_INCOME), $defaultInterest, 'Interessi di mora attivi');

        return $this->forEffect($effect, $date, 'PRT', $sourceId, $description, $bankId, $lines);
    }

    private function onHand(PortfolioEffect $effect): string
    {
        return $this->role($effect->effect_type->isCheck() ? Role::CHECKS_ON_HAND : Role::BILLS_IN_PORTFOLIO);
    }

    private function role(Role $role): string
    {
        return 'r:'.$role->value;
    }

    /**
     * The effects leave the vault: the bills and the cheques are credited to their accounts.
     *
     * @param  array{bills: string, checks: string, commission: string}  $totals
     * @return list<array{key: string, debit_amount: string, credit_amount: string, description: string}>
     */
    private function releaseFromVault(array $totals, string $description): array
    {
        return [
            $this->credit($this->role(Role::BILLS_IN_PORTFOLIO), $totals['bills'], $description),
            $this->credit($this->role(Role::CHECKS_ON_HAND), $totals['checks'], $description),
        ];
    }

    /**
     * @param  iterable<BillDiscountListItem>  $items
     * @return array{bills: string, checks: string, commission: string}
     */
    private function totals(iterable $items): array
    {
        $bills = '0.00';
        $checks = '0.00';
        $commission = '0.00';

        foreach ($items as $item) {
            $isCheck = $item->effect()->firstOrFail()->effect_type->isCheck();
            $amount = (string) $item->nominal_amount;

            if ($isCheck) {
                $checks = Money::add($checks, $amount);
            } else {
                $bills = Money::add($bills, $amount);
            }

            $commission = Money::add($commission, (string) $item->commission_amount);
        }

        return ['bills' => $bills, 'checks' => $checks, 'commission' => $commission];
    }

    /**
     * Memo accounts of the contingent liability: opened (debit risk, credit counter) or closed (the reverse).
     *
     * @return list<array{key: string, debit_amount: string, credit_amount: string, description: string}>
     */
    private function risk(Role $risk, Role $counter, string $amount, bool $close): array
    {
        return $close
            ? [$this->debit($this->role($counter), $amount, 'Chiusura conti d\'ordine'), $this->credit($this->role($risk), $amount, 'Chiusura rischi')]
            : [$this->debit($this->role($risk), $amount, 'Rischi per effetti ceduti'), $this->credit($this->role($counter), $amount, 'Conti d\'ordine effetti ceduti')];
    }

    /**
     * @param  list<array{key: string, debit_amount: string, credit_amount: string, description: string}>  $lines
     */
    private function forEffect(PortfolioEffect $effect, string $date, string $prefix, string $sourceId, string $description, ?string $bankAccountId, array $lines): PostingPlan
    {
        return new PostingPlan((string) $effect->tenant_id, (string) ($effect->company_id ?? $effect->tenant_id), $date, $prefix, 'portfolio_effect', $sourceId, $description, $bankAccountId, $this->clean($lines));
    }

    /**
     * @param  list<array{key: string, debit_amount: string, credit_amount: string, description: string}>  $lines
     */
    private function forList(BillDiscountList $list, string $date, string $prefix, string $sourceId, string $description, array $lines): PostingPlan
    {
        return new PostingPlan((string) $list->tenant_id, (string) ($list->company_id ?? $list->tenant_id), $date, $prefix, 'portfolio_discount_list', $sourceId, $description, (string) $list->company_bank_account_id, $this->clean($lines));
    }

    /**
     * @param  list<array{key: string, debit_amount: string, credit_amount: string, description: string}>  $lines
     * @return list<array{key: string, debit_amount: string, credit_amount: string, description: string}>
     */
    private function clean(array $lines): array
    {
        return array_values(array_filter($lines, static fn (array $line): bool => bccomp($line['debit_amount'], '0', 2) > 0 || bccomp($line['credit_amount'], '0', 2) > 0));
    }

    /**
     * @return array{key: string, debit_amount: string, credit_amount: string, description: string}
     */
    private function debit(string $key, string $amount, string $description): array
    {
        return ['key' => $key, 'debit_amount' => $amount, 'credit_amount' => '0.00', 'description' => $description];
    }

    /**
     * @return array{key: string, debit_amount: string, credit_amount: string, description: string}
     */
    private function credit(string $key, string $amount, string $description): array
    {
        return ['key' => $key, 'debit_amount' => '0.00', 'credit_amount' => $amount, 'description' => $description];
    }
}
