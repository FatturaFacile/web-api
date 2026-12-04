<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\RecoveryStatus;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\BillDiscountCalculator;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\EffectAllocation;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use Modules\BillsPortfolio\Models\ProtestDossier;

/**
 * The operations of the vault on one effect: endorsement to a supplier, collection or payment, and the total or partial renewal with the deferral
 * interest. Every move goes through the state machine, posts its Prima Nota and writes the audit trail.
 */
final class EffectLifecycle
{
    public function __construct(
        private readonly EffectRegistry $registry,
        private readonly StampRuleService $stamps,
        private readonly ScheduleCoverage $coverage,
        private readonly PortfolioPostingPlanner $planner,
        private readonly PortfolioLedgerPoster $poster,
        private readonly LifecycleRecorder $recorder,
    ) {}

    /**
     * Girata a fornitore: the supplier debt (optionally the chosen open items, which must add up to the effect) closes against the effect.
     *
     * @param  array{supplier_id: string, endorsed_at?: string|null, allocations?: list<array{ap_open_item_id: string, amount: string|float|int}>, notes?: string|null}  $data
     */
    public function endorse(string $id, array $data, ?string $userId): PortfolioEffect
    {
        return DB::transaction(function () use ($id, $data, $userId): PortfolioEffect {
            $effect = $this->lock($id);

            if ($effect->direction !== EffectDirection::ATTIVO) {
                throw PortfolioException::because('only_receivable_effects');
            }

            EffectStateMachine::assert($effect->status, EffectStatus::GIRATO_A_FORNITORE, $effect->effect_type);

            $supplier = Contact::query()->find((string) $data['supplier_id']);
            $type = $supplier === null ? null : (is_object($supplier->type) ? $supplier->type->value : (string) $supplier->type);

            if ($supplier === null || ! in_array($type, ['supplier', 'both'], true)) {
                throw PortfolioException::because('supplier_required');
            }

            $rows = array_values((array) ($data['allocations'] ?? []));
            $offset = Money::sum(array_map(static fn (array $row): string => Money::norm($row['amount']), $rows));

            if ($rows !== [] && Money::compare($offset, (string) $effect->amount) !== 0) {
                throw PortfolioException::because('endorsement_amount_mismatch', ['effect' => (string) $effect->amount, 'offset' => $offset]);
            }

            $date = (string) ($data['endorsed_at'] ?? now()->toDateString());
            $contingent = (bool) config('bills_portfolio.endorsement_contingent_liability', true);
            $from = $effect->status;

            $entry = $this->poster->post($this->planner->endorsement($effect, $date, $contingent), $userId);
            $this->coverage->settlePayables($effect, (string) $supplier->id, EffectAllocation::ENDORSEMENT_OFFSET, $rows, $date, $userId);

            $effect->forceFill(['status' => EffectStatus::GIRATO_A_FORNITORE->value, 'endorsed_to_supplier_id' => $supplier->id, 'endorsed_at' => $date, 'updated_by' => $userId])->save();
            $this->recorder->record($effect, 'ENDORSED', $from, EffectStatus::GIRATO_A_FORNITORE, $userId, [
                'amount' => (string) $effect->amount,
                'journal_entry_id' => (string) $entry->id,
                'occurred_at' => $date,
                'notes' => $data['notes'] ?? null,
                'financials' => ['contingent_memo' => $contingent, 'supplier_id' => (string) $supplier->id, 'open_items_offset' => $offset],
            ]);

            return $this->registry->find($id);
        });
    }

    /**
     * Collection of a receivable (at the counter or at the bank account) or payment of a payable bill; also what the supplier collected of an endorsed
     * effect, and the money received after an unpaid or a protest. The effects presented to the bank settle through their list.
     *
     * @param  array{bank_account_id?: string|null, settled_at?: string|null, notes?: string|null}  $data
     */
    public function settle(string $id, array $data, ?string $userId): PortfolioEffect
    {
        return DB::transaction(function () use ($id, $data, $userId): PortfolioEffect {
            $effect = $this->lock($id);
            $target = $effect->direction === EffectDirection::ATTIVO ? EffectStatus::INCASSATO : EffectStatus::PAGATO;
            $from = $effect->status;
            EffectStateMachine::assert($from, $target, $effect->effect_type);

            if ($from->isWithBank()) {
                throw PortfolioException::because('settle_through_list');
            }

            $date = (string) ($data['settled_at'] ?? now()->toDateString());
            $bankId = $data['bank_account_id'] ?? null;
            $amount = (string) $effect->amount;
            $financials = [];

            if ($from === EffectStatus::IN_PORTAFOGLIO) {
                $entry = $this->poster->post($this->planner->directSettlement($effect, $date, $bankId), $userId);
            } elseif ($from === EffectStatus::GIRATO_A_FORNITORE) {
                $entry = $this->recorder->contingentRecorded($effect) ? $this->poster->post($this->planner->endorsedCollected($effect, $date), $userId) : null;
            } else {
                $dossiers = ProtestDossier::query()->where('portfolio_effect_id', $effect->id)->where('recovery_status', '!=', RecoveryStatus::CHIUSO->value)->get();
                $recharged = Money::sum($dossiers->map(static fn (ProtestDossier $dossier): string => (string) $dossier->total_recharged_amount)->all());
                $amount = $effect->direction === EffectDirection::ATTIVO ? Money::add((string) $effect->amount, $recharged) : (string) $effect->amount;
                $entry = $this->poster->post($this->planner->recovery($effect, $amount, $date, $bankId), $userId);
                $financials = ['recharged' => $recharged];

                foreach ($dossiers as $dossier) {
                    $this->coverage->closeReopened($dossier->reopened_installment_ids ?? [], 'RECOVERED');
                    $dossier->forceFill(['recovery_status' => RecoveryStatus::CHIUSO->value, 'closed_at' => $date, 'updated_by' => $userId])->save();
                }
            }

            $effect->forceFill(['status' => $target->value, 'settled_at' => $date, 'bank_account_id' => $bankId ?? $effect->bank_account_id, 'updated_by' => $userId])->save();
            $this->recorder->record($effect, $target === EffectStatus::INCASSATO ? 'COLLECTED' : 'PAID', $from, $target, $userId, [
                'amount' => $amount,
                'journal_entry_id' => $entry !== null ? (string) $entry->id : null,
                'occurred_at' => $date,
                'notes' => $data['notes'] ?? null,
                'financials' => $financials,
            ]);

            return $this->registry->find($id);
        });
    }

    /**
     * The figures of a renewal (also the preview): the balance to renew (the nominal and, for an unpaid or protested effect, the costs charged), the
     * payment on account, the deferral interest on the residual and the amount of the new bill.
     *
     * @param  array{new_due_date: string, interest_rate_percentage?: string|float|int|null, deferral_days?: int|null, partial_payment_amount?: string|float|int|null}  $data
     * @return array<string, mixed>
     */
    public function figures(PortfolioEffect $effect, array $data): array
    {
        $payment = Money::norm($data['partial_payment_amount'] ?? 0);
        $charges = $this->openCharges($effect);
        $balance = Money::add((string) $effect->amount, $charges);

        if (Money::compare($payment, $balance) > 0) {
            throw PortfolioException::because('payment_exceeds_balance', ['balance' => $balance, 'payment' => $payment]);
        }

        $residual = Money::sub($balance, $payment);
        $days = isset($data['deferral_days']) && $data['deferral_days'] !== null
            ? (int) $data['deferral_days']
            : max(0, (int) CarbonImmutable::parse($effect->due_date)->diffInDays(CarbonImmutable::parse($data['new_due_date']), false));
        $rate = Money::norm($data['interest_rate_percentage'] ?? 0);
        $interest = Money::interest($residual, $rate, $days, BillDiscountCalculator::dayBasis((string) $effect->currency));
        $new = Money::add($residual, $interest);

        if (! Money::isPositive($new)) {
            throw PortfolioException::because('renewal_nothing_left');
        }

        $stamp = $this->stamps->assess($effect->effect_type, $new, $data['stamp_duty_declared'] ?? null, now()->toDateString());

        return [
            'original_amount' => (string) $effect->amount,
            'charges_amount' => $charges,
            'balance_amount' => $balance,
            'partial_payment_amount' => $payment,
            'residual_amount' => $residual,
            'interest_rate_percentage' => $rate,
            'deferral_days' => $days,
            'interest_amount' => $interest,
            'new_amount' => $new,
            'new_due_date' => (string) $data['new_due_date'],
            'stamp' => $stamp,
        ];
    }

    /**
     * Rinnovo totale o parziale: the original effect is closed as renewed, the deferral interest accrues (exempt from VAT, Art. 10 DPR 633/72), the
     * payment on account is booked and a new effect for the residual plus interest takes over the covered installments.
     *
     * @param  array{new_due_date: string, new_effect_number?: string|null, interest_rate_percentage?: string|float|int|null, deferral_days?: int|null, partial_payment_amount?: string|float|int|null, bank_account_id?: string|null, stamp_duty_declared?: string|float|null, renewed_at?: string|null, notes?: string|null}  $data
     * @return array{original: PortfolioEffect, renewal: PortfolioEffect}
     */
    public function renew(string $id, array $data, ?string $userId): array
    {
        return DB::transaction(function () use ($id, $data, $userId): array {
            $effect = $this->lock($id);
            EffectStateMachine::assert($effect->status, EffectStatus::RINNOVATO, $effect->effect_type);

            $date = (string) ($data['renewed_at'] ?? now()->toDateString());
            $figures = $this->figures($effect, $data);

            if (Money::isPositive($figures['partial_payment_amount']) && empty($data['bank_account_id'])) {
                throw PortfolioException::because('bank_account_required');
            }

            $count = PortfolioEffect::query()->where('renewed_from_effect_id', $effect->id)->count();
            $renewal = PortfolioEffect::query()->create([
                'tenant_id' => $effect->tenant_id,
                'company_id' => $effect->company_id,
                'protocol_number' => $this->nextProtocol($date),
                'effect_type' => $effect->effect_type->value,
                'direction' => $effect->direction->value,
                'status' => EffectStatus::IN_PORTAFOGLIO->value,
                'effect_number' => (string) ($data['new_effect_number'] ?? $effect->effect_number.'/R'.($count + 1)),
                'issue_date' => $date,
                'due_date' => $figures['new_due_date'],
                'amount' => $figures['new_amount'],
                'currency' => $effect->currency,
                'payment_place' => $effect->payment_place,
                'domicile_bank_name' => $effect->domicile_bank_name,
                'abi' => $effect->abi,
                'cab' => $effect->cab,
                'iban' => $effect->iban,
                'swiss_iid' => $effect->swiss_iid,
                'bic' => $effect->bic,
                'customer_id' => $effect->customer_id,
                'supplier_id' => $effect->supplier_id,
                'drawer_name' => $effect->drawer_name,
                'drawee_name' => $effect->drawee_name,
                'payee_name' => $effect->payee_name,
                'stamp_rate_per_mille' => $figures['stamp']['rate_per_mille'],
                'stamp_duty_expected' => $figures['stamp']['expected'],
                'stamp_duty_declared' => $figures['stamp']['declared'],
                'stamp_duty_status' => $figures['stamp']['status'],
                'value_days' => $effect->value_days,
                'renewed_from_effect_id' => $effect->id,
                'renewal_interest_amount' => $figures['interest_amount'],
                'bank_account_id' => $effect->bank_account_id,
                'created_by' => $userId,
            ]);

            $bankId = $data['bank_account_id'] ?? null;
            $entry = $this->poster->post($this->planner->renewal($effect, $renewal, $figures['interest_amount'], $figures['partial_payment_amount'], $bankId, $date), $userId);
            $renewal->registration_journal_entry_id = (string) $entry->id;
            $renewal->save();

            $this->carryOverCoverage($effect, $renewal);
            $this->closeCases($effect, $date, $userId);

            $from = $effect->status;
            $effect->forceFill(['status' => EffectStatus::RINNOVATO->value, 'settled_at' => $date, 'updated_by' => $userId])->save();
            $this->recorder->record($effect, 'RENEWED', $from, EffectStatus::RINNOVATO, $userId, [
                'amount' => (string) $effect->amount,
                'journal_entry_id' => (string) $entry->id,
                'occurred_at' => $date,
                'notes' => $data['notes'] ?? null,
                'financials' => [
                    'interest' => $figures['interest_amount'], 'partial_payment' => $figures['partial_payment_amount'], 'charges' => $figures['charges_amount'],
                    'deferral_days' => $figures['deferral_days'], 'rate' => $figures['interest_rate_percentage'], 'renewal_effect_id' => (string) $renewal->id,
                ],
            ]);
            $this->recorder->record($renewal, 'REGISTERED', null, EffectStatus::IN_PORTAFOGLIO, $userId, [
                'amount' => $figures['new_amount'],
                'journal_entry_id' => (string) $entry->id,
                'occurred_at' => $date,
                'financials' => ['renewed_from_effect_id' => (string) $effect->id, 'stamp_duty_status' => $figures['stamp']['status']],
            ]);

            return ['original' => $this->registry->find($id), 'renewal' => $this->registry->find((string) $renewal->id)];
        });
    }

    private function lock(string $id): PortfolioEffect
    {
        return PortfolioEffect::query()->whereKey($id)->lockForUpdate()->first() ?? throw PortfolioException::because('effect_not_found', [], 404);
    }

    /** The costs charged to the customer by the open dossiers of an unpaid or protested effect. */
    private function openCharges(PortfolioEffect $effect): string
    {
        if ($effect->direction !== EffectDirection::ATTIVO || ! $effect->status->isException()) {
            return '0.00';
        }

        $total = '0.00';

        foreach (ProtestDossier::query()->where('portfolio_effect_id', $effect->id)->where('recovery_status', '!=', RecoveryStatus::CHIUSO->value)->get() as $dossier) {
            $total = Money::add($total, (string) $dossier->total_recharged_amount);
        }

        return $total;
    }

    /**
     * The new effect covers the installments the original covered (the history rows stay on the original); a payment on account reduces the
     * allocations in proportion, the last one takes the rounding.
     */
    private function carryOverCoverage(PortfolioEffect $original, PortfolioEffect $renewal): void
    {
        $rows = $this->coverage->receivablesOf($original);

        if ($rows->isEmpty()) {
            return;
        }

        $covered = Money::sum($rows->map(static fn (EffectAllocation $row): string => (string) $row->amount)->all());
        $target = Money::compare((string) $renewal->amount, $covered) < 0 ? (string) $renewal->amount : $covered;
        $left = $target;

        foreach ($rows->values() as $index => $row) {
            $last = $index === $rows->count() - 1;
            $share = $last ? $left : Money::halfUp(bcdiv(bcmul((string) $row->amount, $target, 8), $covered, 8));
            $share = Money::compare($share, $left) > 0 ? $left : $share;
            $left = Money::sub($left, $share);

            if (Money::isPositive($share)) {
                EffectAllocation::query()->create([
                    'tenant_id' => $renewal->tenant_id,
                    'company_id' => $renewal->company_id,
                    'portfolio_effect_id' => $renewal->id,
                    'kind' => EffectAllocation::COVERS_RECEIVABLE,
                    'invoice_installment_id' => $row->invoice_installment_id,
                    'invoice_id' => $row->invoice_id,
                    'amount' => $share,
                ]);
            }

            if ($row->reversed_at === null) {
                $row->reversed_at = now();
                $row->save();
            }
        }
    }

    /** The renewal settles the open cases of an unpaid or protested effect and the receivables they reopened. */
    private function closeCases(PortfolioEffect $effect, string $date, ?string $userId): void
    {
        foreach (ProtestDossier::query()->where('portfolio_effect_id', $effect->id)->where('recovery_status', '!=', RecoveryStatus::CHIUSO->value)->get() as $dossier) {
            $this->coverage->closeReopened($dossier->reopened_installment_ids ?? [], 'RENEWED_BY_EFFECT');
            $dossier->forceFill(['recovery_status' => RecoveryStatus::CHIUSO->value, 'closed_at' => $date, 'updated_by' => $userId])->save();
        }
    }

    private function nextProtocol(string $date): string
    {
        $year = substr($date, 0, 4);
        $count = PortfolioEffect::query()->withTrashed()->where('protocol_number', 'like', "EF-{$year}-%")->count();

        return sprintf('EF-%s-%06d', $year, $count + 1);
    }
}
