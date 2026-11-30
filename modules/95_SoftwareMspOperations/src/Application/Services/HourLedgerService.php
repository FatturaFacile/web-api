<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\SoftwareMspOperations\Application\Support\LedgerOutcome;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\LedgerKind;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Services\DeductionCalculator;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\DeductionBreakdown;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

/**
 * The prepaid-hours ledger of a contract: every change of the balance is an immutable entry. Time worked on tickets is deducted with the grace, rounding
 * and multiplier rules of the contract under a row lock, so two technicians logging time at once never overdraw the same hours; adjustments, top-ups
 * and reversals are new entries that point to what they correct.
 */
final class HourLedgerService
{
    public function __construct(
        private readonly ContractRules $rules,
        private readonly DeductionCalculator $calculator,
        private readonly RenewalService $renewals,
    ) {}

    /**
     * The deduction a time worked would cause, without booking it (the ticket widget and the simulator of the contract page).
     *
     * @return array<string, mixed>
     */
    public function preview(MspContract $contract, int $minutes, CarbonInterface $at, TicketPriority $priority): array
    {
        $breakdown = $this->breakdown($contract, $minutes, $at, $priority);
        $balance = $contract->balanceHours();

        return $breakdown->toArray() + [
            'balance_before' => (float) $balance,
            'balance_after' => (float) Decimal::sub($balance, Decimal::min($breakdown->deductedHours, Decimal::max($balance, '0')), 4),
            'covered' => true,
            'contract_id' => (string) $contract->id,
        ];
    }

    public function breakdown(MspContract $contract, int $minutes, CarbonInterface $at, TicketPriority $priority): DeductionBreakdown
    {
        return $this->calculator->calculate($minutes, $this->rules->policy($contract), $this->rules->band($contract, $at), $priority);
    }

    /**
     * Books the time worked on a ticket. A time entry is booked once (replays return the first entry); a balance that cannot cover the hours is emptied
     * and the outcome tells how much is left over to bill.
     *
     * @throws MspException contract_not_active
     */
    public function deductTicketTime(
        MspContract $contract,
        string $ticketId,
        ?string $timeEntryId,
        int $minutes,
        CarbonInterface $workedAt,
        TicketPriority $priority,
        ?string $technicianId = null,
        ?string $description = null,
        ?string $userId = null,
    ): LedgerOutcome {
        $key = $timeEntryId !== null ? 'ticket-time:'.$timeEntryId : null;

        $outcome = DB::transaction(function () use ($contract, $ticketId, $timeEntryId, $minutes, $workedAt, $priority, $technicianId, $description, $userId, $key): LedgerOutcome {
            $breakdown = null;

            if ($key !== null) {
                $existing = TicketTimeDeduction::query()->where('idempotency_key', $key)->first();

                if ($existing !== null) {
                    $breakdown = $this->breakdown($contract, $minutes, $workedAt, $priority);

                    return new LedgerOutcome($existing, $breakdown, $breakdown->deductedHours, (string) $existing->getRawOriginal('deducted_hours'), bccomp((string) $existing->getRawOriginal('deducted_hours'), $breakdown->deductedHours, 4) < 0);
                }
            }

            $locked = $this->lock($contract);

            if ($locked->status !== ContractStatus::ACTIVE) {
                throw MspException::because('contract_not_active', ['status' => $locked->status->value]);
            }

            $breakdown = $this->breakdown($locked, $minutes, $workedAt, $priority);
            $balance = $locked->balanceHours();
            $applied = Decimal::min($breakdown->deductedHours, Decimal::max($balance, '0'));
            $locked->consumed_hours = Decimal::add((string) ($locked->getAttributes()['consumed_hours'] ?? '0'), $applied, 4);
            $after = $locked->balanceHours();

            if (! Decimal::isPositive($after)) {
                $locked->status = ContractStatus::DEPLETED;
            }

            $locked->save();

            $entry = TicketTimeDeduction::query()->create([
                'msp_contract_id' => (string) $locked->id,
                'ticket_id' => $ticketId,
                'time_entry_id' => $timeEntryId,
                'technician_id' => $technicianId,
                'operator_user_id' => $userId,
                'kind' => LedgerKind::TICKET_TIME,
                'worked_at' => $workedAt,
                'raw_minutes' => $breakdown->rawMinutes,
                'grace_applied' => $breakdown->graceApplied,
                'rounded_minutes' => $breakdown->roundedMinutes,
                'time_band' => $breakdown->band,
                'priority' => $breakdown->priority,
                'multiplier' => $breakdown->multiplier,
                'deducted_hours' => $applied,
                'credited_hours' => '0',
                'balance_after' => $after,
                'description' => $description !== null ? mb_substr($description, 0, 300) : null,
                'idempotency_key' => $key,
                'created_by' => $userId,
            ]);

            return new LedgerOutcome($entry, $breakdown, $breakdown->deductedHours, $applied, Decimal::cmp($applied, $breakdown->deductedHours, 4) < 0);
        });

        // Outside the transaction: the renewal quote has its own writes.
        $this->renewals->evaluateLowBalance($outcome->entry->contract()->firstOrFail());

        return $outcome;
    }

    /**
     * Manual correction of the balance: a credit adds hours, a debit takes them (never more than the balance).
     *
     * @throws MspException balance_insufficient
     */
    public function adjust(MspContract $contract, string $direction, string $hours, string $reason, ?string $userId): TicketTimeDeduction
    {
        $hours = Decimal::hours($hours);

        $entry = DB::transaction(function () use ($contract, $direction, $hours, $reason, $userId): TicketTimeDeduction {
            $locked = $this->lock($contract);
            $credit = $direction === 'credit';

            if (! $credit && Decimal::cmp($hours, $locked->balanceHours(), 4) > 0) {
                throw MspException::because('balance_insufficient', ['balance' => $locked->balanceHours()]);
            }

            return $this->append($locked, $credit ? LedgerKind::MANUAL_CREDIT : LedgerKind::MANUAL_DEBIT, $credit ? '0' : $hours, $credit ? $hours : '0', $reason, $userId, creditsPurchase: false);
        });

        $this->renewals->evaluateLowBalance($contract->refresh());

        return $entry;
    }

    /**
     * Purchase of more hours on the same contract (an extra pack).
     */
    public function topUp(MspContract $contract, string $hours, ?string $reference, ?string $userId): TicketTimeDeduction
    {
        $hours = Decimal::hours($hours);

        return DB::transaction(function () use ($contract, $hours, $reference, $userId): TicketTimeDeduction {
            $locked = $this->lock($contract);

            if (! in_array($locked->status, [ContractStatus::ACTIVE, ContractStatus::DEPLETED], true)) {
                throw MspException::because('contract_not_active', ['status' => $locked->status->value]);
            }

            return $this->append($locked, LedgerKind::TOP_UP, '0', $hours, $reference, $userId, creditsPurchase: true);
        });
    }

    /**
     * Reverses a deduction (a time entry booked by mistake): a new entry gives the hours back. An entry is reversed once; a credit is not reversible.
     *
     * @throws MspException not_reversible|already_reversed
     */
    public function reverse(string $deductionId, string $reason, ?string $userId): TicketTimeDeduction
    {
        return DB::transaction(function () use ($deductionId, $reason, $userId): TicketTimeDeduction {
            $original = TicketTimeDeduction::query()->findOrFail($deductionId);
            $deducted = (string) $original->getRawOriginal('deducted_hours');

            if (! in_array($original->kind, [LedgerKind::TICKET_TIME, LedgerKind::MANUAL_DEBIT], true) || ! Decimal::isPositive($deducted)) {
                throw MspException::because('not_reversible');
            }

            if (TicketTimeDeduction::query()->where('reverses_id', $original->id)->exists()) {
                throw MspException::because('already_reversed');
            }

            $locked = $this->lock($original->contract()->firstOrFail());
            $entry = $this->append($locked, LedgerKind::REVERSAL, '0', $deducted, $reason, $userId, creditsPurchase: false, reverses: $original, ticketId: $original->ticket_id);

            if ($locked->status === ContractStatus::DEPLETED && Decimal::isPositive($locked->balanceHours())) {
                $locked->status = ContractStatus::ACTIVE;
                $locked->save();
            }

            return $entry;
        });
    }

    /**
     * Whether a ledger entry has been reversed.
     */
    public function isReversed(string $deductionId): bool
    {
        return TicketTimeDeduction::query()->where('reverses_id', $deductionId)->exists();
    }

    /**
     * @return Builder<TicketTimeDeduction>
     */
    public function ledgerQuery(string $contractId, ?string $kind = null): Builder
    {
        return TicketTimeDeduction::query()
            ->where('msp_contract_id', $contractId)
            ->when($kind !== null && $kind !== '', static fn (Builder $query) => $query->where('kind', $kind))
            ->orderByDesc('worked_at')
            ->orderByDesc('id');
    }

    private function lock(MspContract $contract): MspContract
    {
        return MspContract::query()->whereKey($contract->id)->lockForUpdate()->firstOrFail();
    }

    private function append(MspContract $locked, LedgerKind $kind, string $deducted, string $credited, ?string $reason, ?string $userId, bool $creditsPurchase, ?TicketTimeDeduction $reverses = null, ?string $ticketId = null): TicketTimeDeduction
    {
        $attributes = $locked->getAttributes();

        if ($creditsPurchase) {
            $locked->purchased_hours = Decimal::add((string) ($attributes['purchased_hours'] ?? '0'), $credited, 4);
        } else {
            $consumed = Decimal::add((string) ($attributes['consumed_hours'] ?? '0'), $deducted, 4);
            $locked->consumed_hours = Decimal::max(Decimal::sub($consumed, $credited, 4), '0');
        }

        $after = $locked->balanceHours();

        if ($locked->status === ContractStatus::DEPLETED && Decimal::isPositive($after)) {
            $locked->status = ContractStatus::ACTIVE;
        }

        if (Decimal::cmp($after, (string) ($attributes['min_hours_threshold'] ?? '0'), 4) > 0) {
            $locked->low_balance_notified_at = null;
        }

        $locked->save();

        return TicketTimeDeduction::query()->create([
            'msp_contract_id' => (string) $locked->id,
            'ticket_id' => $ticketId,
            'operator_user_id' => $userId,
            'reverses_id' => $reverses?->id,
            'kind' => $kind,
            'worked_at' => now(),
            'deducted_hours' => $deducted,
            'credited_hours' => $credited,
            'balance_after' => $after,
            'reason' => $reason,
            'created_by' => $userId,
        ]);
    }
}
