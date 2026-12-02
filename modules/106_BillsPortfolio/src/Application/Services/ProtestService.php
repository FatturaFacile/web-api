<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Event;
use Modules\BillsPortfolio\Domain\Data\PostingPlan;
use Modules\BillsPortfolio\Domain\Enums\DossierKind;
use Modules\BillsPortfolio\Domain\Enums\EffectDirection;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Enums\RecoveryStatus;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Events\EffectReturned;
use Modules\BillsPortfolio\Models\BillDiscountListItem;
use Modules\BillsPortfolio\Models\EffectAllocation;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use Modules\BillsPortfolio\Models\ProtestDossier;
use Modules\CollectionRemittances\Models\PenaltyDebitNote;

/**
 * Recalls, unpaid returns and protests. The effect moves to its exception status, the Prima Nota reverses the bank credit (or the endorsement) and
 * reopens the receivable of the customer for the nominal, the bank and protest fees (outlays outside VAT, Art. 15 DPR 633/72) and the default interest;
 * the covered installments of the schedule are reopened as overdue receivables; the castelletto is released; unpaid and protest block the commercial
 * credit of the customer (listener) and lower its collection rating. The dossier follows the recovery: charged back, legal recovery, closed.
 */
final class ProtestService
{
    private const array RECOVERY_FLOW = [
        'APERTO' => ['RIADDEBITATO', 'IN_RECUPERO_LEGALE', 'CHIUSO'],
        'RIADDEBITATO' => ['IN_RECUPERO_LEGALE', 'CHIUSO'],
        'IN_RECUPERO_LEGALE' => ['CHIUSO'],
        'CHIUSO' => [],
    ];

    private const array EVENT_TYPES = ['RICHIAMO' => 'RECALLED', 'INSOLUTO' => 'UNPAID', 'PROTESTATO' => 'PROTESTED'];

    public function __construct(
        private readonly EffectRegistry $registry,
        private readonly ScheduleCoverage $coverage,
        private readonly PortfolioPostingPlanner $planner,
        private readonly PortfolioLedgerPoster $poster,
        private readonly LifecycleRecorder $recorder,
        private readonly DiscountListService $lists,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  kind, recovery_status, customer_id, effect_id
     * @return LengthAwarePaginator<int, ProtestDossier>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ProtestDossier::query()->with(['effect', 'customer'])->orderByDesc('event_date')->orderByDesc('case_number');

        foreach (['kind' => 'kind', 'recovery_status' => 'recovery_status', 'customer_id' => 'customer_id', 'effect_id' => 'portfolio_effect_id'] as $filter => $column) {
            if (! empty($filters[$filter])) {
                $query->where($column, (string) $filters[$filter]);
            }
        }

        return $query->paginate($perPage);
    }

    public function find(string $id): ProtestDossier
    {
        return ProtestDossier::query()->with(['effect', 'customer'])->find($id) ?? throw PortfolioException::because('dossier_not_found', [], 404);
    }

    /**
     * What registering the case would do: the entry of the Prima Nota, the receivable and the schedule items that reopen, the castelletto released and
     * the credit block. Nothing is changed.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    public function preview(string $effectId, array $data): array
    {
        $effect = $this->registry->find($effectId);
        $prepared = $this->prepare($effect, $data);
        $allocations = $this->coverage->receivablesOf($effect)->filter(static fn (EffectAllocation $row): bool => $row->reversed_at === null);

        return [
            'kind' => $prepared['kind']->value,
            'from_status' => $effect->status->value,
            'to_status' => $prepared['kind']->effectStatus()->value,
            'nominal_amount' => (string) $effect->amount,
            'bank_fees_amount' => $prepared['bank_fees'],
            'protest_fees_amount' => $prepared['protest_fees'],
            'default_interest_amount' => $prepared['interest'],
            'total_recharged_amount' => $prepared['recharged'],
            'reopened_receivable_amount' => $effect->direction === EffectDirection::ATTIVO ? Money::add($effect->status === EffectStatus::INSOLUTO ? '0.00' : (string) $effect->amount, $prepared['recharged']) : '0.00',
            'fees_vat_exempt' => true,
            'accounting' => $this->poster->describe($prepared['plan']),
            'reopened_installments' => $allocations->map(static fn (EffectAllocation $row): array => ['installment_id' => $row->invoice_installment_id, 'invoice_id' => $row->invoice_id, 'amount' => (string) $row->amount])->values()->all(),
            'castelletto_released_amount' => $prepared['item'] !== null ? (string) $prepared['item']->exposure_amount : '0.00',
            'supplier_items_reopened' => $effect->status === EffectStatus::GIRATO_A_FORNITORE,
            'credit_block' => $prepared['kind']->blocksCredit() && $effect->direction === EffectDirection::ATTIVO && $effect->customer_id !== null,
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function register(string $effectId, array $data, ?string $userId): ProtestDossier
    {
        return DB::transaction(function () use ($effectId, $data, $userId): ProtestDossier {
            $effect = PortfolioEffect::query()->whereKey($effectId)->lockForUpdate()->first() ?? throw PortfolioException::because('effect_not_found', [], 404);
            $prepared = $this->prepare($effect, $data);
            /** @var DossierKind $kind */
            $kind = $prepared['kind'];
            $date = (string) $prepared['date'];
            $origin = $effect->status;
            $to = $kind->effectStatus();

            $entry = $this->poster->post($prepared['plan'], $userId);

            if ($prepared['item'] !== null) {
                $item = $prepared['item'];
                $item->forceFill(['status' => BillDiscountListItem::RETURNED, 'released_at' => now()])->save();
                $this->lists->closeIfDone($item->list()->firstOrFail(), $date);
            }

            if ($origin === EffectStatus::GIRATO_A_FORNITORE) {
                $this->coverage->reversePayables($effect, $userId);
            }

            $reopened = [];

            if ($effect->direction === EffectDirection::ATTIVO) {
                $reopened = $origin === EffectStatus::INSOLUTO
                    ? $this->previousReopened($effect, $prepared['recharged'])
                    : $this->coverage->reopen($effect, $date, $prepared['recharged'], $userId);
            }

            $effect->forceFill(['status' => $to->value, 'current_list_id' => null, 'updated_by' => $userId])->save();

            $tenantId = (string) $effect->tenant_id;
            $dossier = ProtestDossier::query()->create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'case_number' => $this->nextCase($date),
                'portfolio_effect_id' => $effect->id,
                'customer_id' => $effect->customer_id,
                'kind' => $kind->value,
                'reason_code' => $data['reason_code'] ?? null,
                'reason' => $data['reason'] ?? null,
                'event_date' => $date,
                'notary_name' => $data['notary_name'] ?? null,
                'nominal_amount' => (string) $effect->amount,
                'bank_fees_amount' => $prepared['bank_fees'],
                'protest_fees_amount' => $prepared['protest_fees'],
                'default_interest_amount' => $prepared['interest'],
                'total_recharged_amount' => $prepared['recharged'],
                'fees_vat_exempt' => true,
                'recovery_status' => RecoveryStatus::APERTO->value,
                'journal_entry_id' => (string) $entry->id,
                'reopened_installment_ids' => $reopened === [] ? null : $reopened,
                'previous_status' => $origin->value,
                'notes' => $data['notes'] ?? null,
                'created_by' => $userId,
            ]);

            $this->recorder->record($effect, self::EVENT_TYPES[$kind->value], $origin, $to, $userId, [
                'amount' => (string) $effect->amount,
                'journal_entry_id' => (string) $entry->id,
                'list_id' => $prepared['item']?->bill_discount_list_id,
                'dossier_id' => (string) $dossier->id,
                'occurred_at' => $date,
                'notes' => $data['reason'] ?? null,
                'financials' => ['bank_fees' => $prepared['bank_fees'], 'protest_fees' => $prepared['protest_fees'], 'default_interest' => $prepared['interest'], 'recharged' => $prepared['recharged'], 'reason_code' => $data['reason_code'] ?? null],
            ]);

            Event::dispatch(new EffectReturned($tenantId, (string) $effect->id, (string) $dossier->id, $effect->direction === EffectDirection::ATTIVO ? $effect->customer_id : null, $kind, (string) $effect->amount, $date, $userId));

            return $this->find((string) $dossier->id);
        });
    }

    /**
     * Charges the costs back to the customer: a draft debit note (the Mod 146 note) for the fees and the interest, and the case moves to RIADDEBITATO.
     */
    public function recharge(string $id, ?string $userId): ProtestDossier
    {
        return DB::transaction(function () use ($id, $userId): ProtestDossier {
            $dossier = ProtestDossier::query()->whereKey($id)->lockForUpdate()->first() ?? throw PortfolioException::because('dossier_not_found', [], 404);

            if ($dossier->recovery_status !== RecoveryStatus::APERTO) {
                throw PortfolioException::because('recovery_transition_not_allowed', ['from' => $dossier->recovery_status->value, 'to' => RecoveryStatus::RIADDEBITATO->value]);
            }

            if (! Money::isPositive((string) $dossier->total_recharged_amount) || $dossier->customer_id === null) {
                throw PortfolioException::because('nothing_to_recharge');
            }

            $effect = PortfolioEffect::query()->findOrFail($dossier->portfolio_effect_id);
            $date = now()->toDateString();
            $invoiceId = EffectAllocation::query()->where('portfolio_effect_id', $effect->id)->where('kind', EffectAllocation::COVERS_RECEIVABLE)->orderBy('created_at')->value('invoice_id');
            $tenantId = (string) $dossier->tenant_id;

            $note = PenaltyDebitNote::query()->create([
                'tenant_id' => $tenantId,
                'company_id' => $tenantId,
                'customer_id' => $dossier->customer_id,
                'invoice_id' => $invoiceId,
                'note_number' => $this->nextNote($date),
                'issue_date' => $date,
                'currency' => $effect->currency,
                'amount' => (string) $dossier->total_recharged_amount,
                'status' => 'DRAFT',
                'description' => 'Spese e interessi effetto '.$effect->effect_number.' ('.$dossier->case_number.')',
                'created_by' => $userId,
            ]);

            $dossier->forceFill(['recovery_status' => RecoveryStatus::RIADDEBITATO->value, 'penalty_debit_note_id' => (string) $note->id, 'updated_by' => $userId])->save();

            return $this->find($id);
        });
    }

    /**
     * Follows the recovery: charged back, legal recovery, closed.
     *
     * @param  array{recovery_status?: string|null, notary_name?: string|null, notes?: string|null}  $data
     */
    public function updateRecovery(string $id, array $data, ?string $userId): ProtestDossier
    {
        return DB::transaction(function () use ($id, $data, $userId): ProtestDossier {
            $dossier = ProtestDossier::query()->whereKey($id)->lockForUpdate()->first() ?? throw PortfolioException::because('dossier_not_found', [], 404);
            $changes = ['updated_by' => $userId];

            foreach (['notary_name', 'notes'] as $field) {
                if (array_key_exists($field, $data)) {
                    $changes[$field] = $data[$field];
                }
            }

            $target = $data['recovery_status'] ?? null;

            if ($target !== null && $target !== $dossier->recovery_status->value) {
                if (! in_array($target, self::RECOVERY_FLOW[$dossier->recovery_status->value], true)) {
                    throw PortfolioException::because('recovery_transition_not_allowed', ['from' => $dossier->recovery_status->value, 'to' => $target]);
                }

                $changes['recovery_status'] = $target;
                $changes['closed_at'] = $target === RecoveryStatus::CHIUSO->value ? now()->toDateString() : null;
            }

            $dossier->forceFill($changes)->save();

            return $this->find($id);
        });
    }

    /**
     * The open cases of the portfolio by kind and recovery status.
     *
     * @return array<string, mixed>
     */
    public function summary(): array
    {
        $open = ProtestDossier::query()->where('recovery_status', '!=', RecoveryStatus::CHIUSO->value);
        $byKind = [];

        foreach (DossierKind::cases() as $kind) {
            $query = (clone $open)->where('kind', $kind->value);
            $byKind[$kind->value] = ['count' => (clone $query)->count(), 'amount' => Money::norm((clone $query)->sum('nominal_amount')), 'recharged' => Money::norm((clone $query)->sum('total_recharged_amount'))];
        }

        $byRecovery = [];

        foreach (RecoveryStatus::cases() as $status) {
            $byRecovery[$status->value] = ProtestDossier::query()->where('recovery_status', $status->value)->count();
        }

        return ['open_cases' => (clone $open)->count(), 'by_kind' => $byKind, 'by_recovery_status' => $byRecovery];
    }

    /**
     * The figures and the accounting entry of a case, after the checks.
     *
     * @param  array<string, mixed>  $data
     * @return array{kind: DossierKind, date: string, bank_fees: string, protest_fees: string, interest: string, recharged: string, item: BillDiscountListItem|null, plan: PostingPlan}
     */
    private function prepare(PortfolioEffect $effect, array $data): array
    {
        $kind = DossierKind::from((string) $data['kind']);
        EffectStateMachine::assert($effect->status, $kind->effectStatus(), $effect->effect_type);

        $bankFees = Money::norm($data['bank_fees_amount'] ?? 0);
        $protestFees = Money::norm($data['protest_fees_amount'] ?? 0);
        $interest = Money::norm($data['default_interest_amount'] ?? 0);

        if ($kind === DossierKind::RICHIAMO && (Money::isPositive($protestFees) || Money::isPositive($interest))) {
            throw PortfolioException::because('recall_has_no_protest_costs');
        }

        if ($kind !== DossierKind::PROTESTATO && Money::isPositive($protestFees)) {
            throw PortfolioException::because('protest_fees_require_protest');
        }

        $origin = $effect->status;
        $item = $origin->isWithBank()
            ? BillDiscountListItem::query()->where('portfolio_effect_id', $effect->id)->where('status', BillDiscountListItem::OPEN)->orderByDesc('created_at')->first()
            : null;
        $bankId = $data['bank_account_id'] ?? null;
        $outlays = Money::add($bankFees, $protestFees);

        if ($bankId === null && $item === null && $origin !== EffectStatus::GIRATO_A_FORNITORE && (Money::isPositive($outlays) || Money::isPositive($interest) && $effect->direction === EffectDirection::PASSIVO)) {
            throw PortfolioException::because('bank_account_required');
        }

        $date = (string) ($data['event_date'] ?? now()->toDateString());
        $recharged = $effect->direction === EffectDirection::ATTIVO ? Money::sum([$bankFees, $protestFees, $interest]) : '0.00';
        $plan = $this->planner->returned($effect, $kind, $origin, $item, $bankFees, $protestFees, $interest, $date, $bankId, $this->recorder->contingentRecorded($effect));

        return ['kind' => $kind, 'date' => $date, 'bank_fees' => $bankFees, 'protest_fees' => $protestFees, 'interest' => $interest, 'recharged' => $recharged, 'item' => $item, 'plan' => $plan];
    }

    /**
     * An unpaid effect that is protested later: the costs join the receivables already reopened by the unpaid case.
     *
     * @return list<string>
     */
    private function previousReopened(PortfolioEffect $effect, string $charges): array
    {
        $previous = ProtestDossier::query()->where('portfolio_effect_id', $effect->id)->whereNotNull('reopened_installment_ids')->orderByDesc('created_at')->first();
        $ids = $previous?->reopened_installment_ids ?? [];
        $this->coverage->addCharges($ids, $charges);

        return $ids;
    }

    private function nextCase(string $date): string
    {
        $year = substr($date, 0, 4);
        $count = ProtestDossier::query()->withTrashed()->where('case_number', 'like', "PD-{$year}-%")->count();

        return sprintf('PD-%s-%06d', $year, $count + 1);
    }

    private function nextNote(string $date): string
    {
        $year = substr($date, 0, 4);
        $count = PenaltyDebitNote::query()->withTrashed()->where('note_number', 'like', "ND-{$year}-%")->count();

        return sprintf('ND-%s-%06d', $year, $count + 1);
    }
}
