<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\ServiceManagement\Events\HelpdeskTicketChanged;
use Modules\ServiceManagement\Models\BusinessHoursCalendar;
use Modules\ServiceManagement\Models\Ticket;
use Modules\ServiceManagement\Services\Helpdesk\BusinessHoursClock;
use Modules\SoftwareMspOperations\Domain\Contracts\ElapsedMeter;
use Modules\SoftwareMspOperations\Domain\Enums\BillingLineKind;
use Modules\SoftwareMspOperations\Domain\Enums\CreditStatus;
use Modules\SoftwareMspOperations\Domain\Enums\PenaltyType;
use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Services\PenaltyCalculator;
use Modules\SoftwareMspOperations\Domain\Services\SlaEvaluator;
use Modules\SoftwareMspOperations\Domain\Services\WallClockMeter;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Domain\ValueObjects\SlaProgress;
use Modules\SoftwareMspOperations\Domain\ValueObjects\SlaSnapshot;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\MspSlaCredit;
use Modules\SoftwareMspOperations\Models\MspTicketSla;
use Modules\SoftwareMspOperations\Models\SlaPolicyMatrix;
use Modules\SoftwareMspOperations\Models\SlaPolicyTier;

/**
 * SLA monitoring of the tickets of the customers with a prepaid-hours contract: the timers start from the SLA matrix of the contract with the targets of the
 * ticket priority, stop while the ticket waits for the customer and resume on the reply, and are measured in business hours or on the wall clock. Warnings
 * and breaches are raised once on the helpdesk notification pipeline; the breaches of a period become a service credit at its end.
 */
final class SlaService
{
    public function __construct(
        private readonly SlaEvaluator $evaluator,
        private readonly PenaltyCalculator $penalties,
        private readonly ContractResolver $contracts,
        private readonly BusinessHoursClock $clock,
        private readonly BillingLineWriter $lines,
    ) {}

    // ------------------------------------------------------------------ matrices

    /**
     * @return Collection<int, SlaPolicyMatrix>
     */
    public function matrices(): Collection
    {
        return SlaPolicyMatrix::query()->with('tiers')->orderByDesc('is_default')->orderBy('name')->get();
    }

    /**
     * @throws MspException matrix_not_found
     */
    public function findMatrix(string $id): SlaPolicyMatrix
    {
        return SlaPolicyMatrix::query()->with('tiers')->find($id) ?? throw MspException::because('matrix_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws MspException matrix_tiers_incomplete
     */
    public function saveMatrix(array $data, ?string $id, ?string $userId): SlaPolicyMatrix
    {
        $tiers = (array) ($data['tiers'] ?? []);
        $priorities = array_map(static fn (array $tier): string => (string) ($tier['priority'] ?? ''), $tiers);
        sort($priorities);

        if ($priorities !== TicketPriority::values()) {
            throw MspException::because('matrix_tiers_incomplete');
        }

        return DB::transaction(function () use ($data, $tiers, $id, $userId): SlaPolicyMatrix {
            $matrix = $id !== null ? $this->findMatrix($id) : new SlaPolicyMatrix;
            $matrix->fill([
                'code' => (string) $data['code'],
                'name' => (string) $data['name'],
                'description' => $data['description'] ?? null,
                'uses_business_hours' => (bool) ($data['uses_business_hours'] ?? true),
                'business_hours_calendar_id' => $data['business_hours_calendar_id'] ?? null,
                'warning_percent' => (int) ($data['warning_percent'] ?? config('msp_operations.sla.warning_percent')),
                'pause_statuses' => array_values((array) ($data['pause_statuses'] ?? config('msp_operations.sla.pause_statuses'))),
                'penalty_cap_percent' => $data['penalty_cap_percent'] ?? null,
                'is_default' => (bool) ($data['is_default'] ?? false),
                'is_active' => (bool) ($data['is_active'] ?? true),
                $matrix->exists ? 'updated_by' : 'created_by' => $userId,
            ])->save();

            if ($matrix->is_default) {
                SlaPolicyMatrix::query()->where('id', '!=', $matrix->id)->where('is_default', true)->update(['is_default' => false]);
            }

            foreach ($tiers as $tier) {
                SlaPolicyTier::query()->updateOrCreate(
                    ['sla_policy_matrix_id' => (string) $matrix->id, 'priority' => (string) $tier['priority']],
                    [
                        'frt_minutes' => (int) $tier['frt_minutes'],
                        'resolution_minutes' => (int) $tier['resolution_minutes'],
                        'penalty_type' => (string) ($tier['penalty_type'] ?? PenaltyType::NONE->value),
                        'penalty_value' => (string) ($tier['penalty_value'] ?? '0'),
                    ],
                );
            }

            return $matrix->load('tiers');
        });
    }

    /**
     * @throws MspException matrix_in_use
     */
    public function deleteMatrix(string $id, ?string $userId): void
    {
        $matrix = $this->findMatrix($id);

        if (MspContract::query()->where('sla_policy_matrix_id', $matrix->id)->exists()) {
            throw MspException::because('matrix_in_use');
        }

        DB::transaction(function () use ($matrix, $userId): void {
            $matrix->tiers()->delete();
            $matrix->forceFill(['deleted_by' => $userId])->save();
            $matrix->delete();
        });
    }

    // ------------------------------------------------------------------ ticket timers

    /**
     * Starts the SLA clock of a ticket when its customer has a contract with an SLA matrix (once per ticket).
     */
    public function start(Ticket $ticket): ?MspTicketSla
    {
        $existing = MspTicketSla::query()->where('ticket_id', $ticket->id)->first();

        if ($existing !== null) {
            return $existing;
        }

        $contract = $this->contracts->forSla($ticket);
        $matrix = $contract?->slaMatrix()->with('tiers')->first();

        if ($contract === null || $matrix === null || ! $matrix->is_active) {
            return null;
        }

        $priority = TicketPriority::fromTicket($ticket->priority);
        $tier = $matrix->tiers->firstWhere('priority', $priority->value);

        if ($tier === null) {
            return null;
        }

        $startedAt = CarbonImmutable::instance($ticket->created_at ?? now());
        $paused = in_array((string) $ticket->status, (array) $matrix->pause_statuses, true);

        $sla = MspTicketSla::query()->create([
            'ticket_id' => (string) $ticket->id,
            'msp_contract_id' => (string) $contract->id,
            'sla_policy_matrix_id' => (string) $matrix->id,
            'priority' => $priority,
            'uses_business_hours' => $matrix->uses_business_hours,
            'warning_percent' => $matrix->warning_percent,
            'frt_target_minutes' => $tier->frt_minutes,
            'resolution_target_minutes' => $tier->resolution_minutes,
            'frt_penalty_type' => $tier->penalty_type,
            'frt_penalty_value' => $tier->getRawOriginal('penalty_value'),
            'resolution_penalty_type' => $tier->penalty_type,
            'resolution_penalty_value' => $tier->getRawOriginal('penalty_value'),
            'started_at' => $startedAt,
            'first_response_at' => $ticket->first_responded_at,
            'pauses' => $paused ? [['from' => $startedAt->toIso8601String(), 'to' => null]] : [],
            'phase' => $paused ? SlaPhase::PAUSED : SlaPhase::RUNNING,
        ]);

        $this->refresh($sla);

        return $sla;
    }

    public function recordFirstResponse(string $ticketId, CarbonInterface $at): ?MspTicketSla
    {
        $sla = MspTicketSla::query()->where('ticket_id', $ticketId)->first();

        if ($sla === null || $sla->first_response_at !== null) {
            return $sla;
        }

        $sla->forceFill(['first_response_at' => $at])->save();
        $this->refresh($sla, $at);

        return $sla;
    }

    /**
     * Follows a status change of the ticket: waiting for the customer stops the clock, any other status resumes it, resolving completes it, reopening
     * starts it again.
     */
    public function onStatusChanged(string $ticketId, ?string $from, string $to, CarbonInterface $at): ?MspTicketSla
    {
        $sla = MspTicketSla::query()->where('ticket_id', $ticketId)->first();

        if ($sla === null) {
            return null;
        }

        $at = CarbonImmutable::instance($at);
        $pauseStatuses = (array) ($sla->matrix->pause_statuses ?? config('msp_operations.sla.pause_statuses'));
        $pauses = $this->pausesOf($sla);
        $open = $this->openPauseIndex($pauses);
        $attributes = [];

        if (in_array($to, ['resolved', 'closed'], true)) {
            if ($open !== null) {
                $pauses[$open]['to'] = $at;
            }
            $attributes['resolved_at'] = $sla->resolved_at ?? $at;
            $attributes['first_response_at'] = $sla->first_response_at ?? $at;
        } else {
            if ($from !== null && in_array($from, ['resolved', 'closed'], true)) {
                $attributes['resolved_at'] = null;
            }

            if (in_array($to, $pauseStatuses, true) && $open === null) {
                $pauses[] = ['from' => $at, 'to' => null];
            } elseif (! in_array($to, $pauseStatuses, true) && $open !== null) {
                $pauses[$open]['to'] = $at;
            }
        }

        $sla->forceFill($attributes + ['pauses' => $this->encodePauses($pauses)])->save();
        $this->refresh($sla, $at);

        return $sla;
    }

    /**
     * Recomputes the elapsed minutes, the outcomes and the phase of a timer and stores them.
     */
    public function refresh(MspTicketSla $sla, ?CarbonInterface $now = null): SlaSnapshot
    {
        $snapshot = $this->snapshot($sla, $now);
        $moment = CarbonImmutable::instance($now ?? now());
        $changes = [
            'phase' => $snapshot->phase,
            'frt_outcome' => $snapshot->frtOutcome,
            'resolution_outcome' => $snapshot->resolutionOutcome,
            'frt_elapsed_minutes' => max(0, $snapshot->frtElapsedMinutes),
            'resolution_elapsed_minutes' => max(0, $snapshot->resolutionElapsedMinutes),
        ];

        if ($snapshot->frtOutcome === TargetOutcome::BREACHED && $sla->frt_breached_at === null) {
            $changes['frt_breached_at'] = $moment;
        }

        if ($snapshot->resolutionOutcome === TargetOutcome::BREACHED && $sla->resolution_breached_at === null) {
            $changes['resolution_breached_at'] = $moment;
        }

        $sla->forceFill($changes)->save();

        return $snapshot;
    }

    public function snapshot(MspTicketSla $sla, ?CarbonInterface $now = null): SlaSnapshot
    {
        return $this->evaluator->evaluate(
            (int) $sla->frt_target_minutes,
            (int) $sla->resolution_target_minutes,
            (int) $sla->warning_percent,
            new SlaProgress(
                CarbonImmutable::instance($sla->started_at),
                $sla->first_response_at !== null ? CarbonImmutable::instance($sla->first_response_at) : null,
                $sla->resolved_at !== null ? CarbonImmutable::instance($sla->resolved_at) : null,
                $this->pausesOf($sla),
            ),
            $now ?? now(),
            $this->meter($sla),
        );
    }

    /**
     * Scan of the running timers (scheduled every few minutes): each warning and each breach is raised once, on the helpdesk notification pipeline.
     *
     * @return array{warnings: int, breaches: int}
     */
    public function scan(): array
    {
        $result = ['warnings' => 0, 'breaches' => 0];

        $timers = MspTicketSla::query()->whereIn('phase', [SlaPhase::RUNNING->value, SlaPhase::PAUSED->value])->get();

        foreach ($timers as $sla) {
            $snapshot = $this->refresh($sla);
            $raise = function (string $type, string $target) use ($sla, &$result): void {
                event(new HelpdeskTicketChanged((string) $sla->ticket_id, (string) $sla->tenant_id, $type, null, ['source' => 'msp', 'target' => $target]));
                $result[$type === HelpdeskTicketChanged::SlaBreached ? 'breaches' : 'warnings']++;
            };

            foreach (['frt' => [$snapshot->frtWarning, $snapshot->frtOutcome], 'resolution' => [$snapshot->resolutionWarning, $snapshot->resolutionOutcome]] as $target => [$warning, $outcome]) {
                $warnedColumn = $target.'_warning_sent_at';

                if ($warning && $sla->{$warnedColumn} === null) {
                    $sla->forceFill([$warnedColumn => now()])->save();
                    $raise(HelpdeskTicketChanged::SlaWarning, $target);
                }

                $notifiedColumn = $target.'_breach_notified_at';

                if ($outcome === TargetOutcome::BREACHED && $sla->{$notifiedColumn} === null) {
                    $sla->forceFill([$notifiedColumn => now()])->save();
                    $raise(HelpdeskTicketChanged::SlaBreached, $target);
                }
            }
        }

        return $result;
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MspTicketSla>
     */
    public function searchTimers(array $filters, int $perPage): LengthAwarePaginator
    {
        return MspTicketSla::query()
            ->when(! empty($filters['phase']), static fn (Builder $query) => $query->where('phase', (string) $filters['phase']))
            ->when(! empty($filters['contract_id']), static fn (Builder $query) => $query->where('msp_contract_id', (string) $filters['contract_id']))
            ->when(! empty($filters['outcome']), static fn (Builder $query) => $query->where(static fn (Builder $inner) => $inner->where('frt_outcome', (string) $filters['outcome'])->orWhere('resolution_outcome', (string) $filters['outcome'])))
            ->orderByDesc('started_at')
            ->paginate($perPage);
    }

    public function forTicketOrNull(string $ticketId): ?MspTicketSla
    {
        return MspTicketSla::query()->where('ticket_id', $ticketId)->first();
    }

    /**
     * @throws MspException sla_not_started
     */
    public function forTicket(string $ticketId): MspTicketSla
    {
        $sla = MspTicketSla::query()->where('ticket_id', $ticketId)->first() ?? throw MspException::because('sla_not_started', [], 404);
        $this->refresh($sla);

        return $sla;
    }

    /**
     * Share of the measured targets met in a window (resolved targets and breached ones count; pending ones do not).
     *
     * @return array{met: int, measured: int}
     */
    public function compliance(CarbonInterface $from, CarbonInterface $to): array
    {
        $met = 0;
        $measured = 0;

        foreach (MspTicketSla::query()->whereBetween('started_at', [$from, $to])->get(['frt_outcome', 'resolution_outcome']) as $sla) {
            foreach ([$sla->frt_outcome, $sla->resolution_outcome] as $outcome) {
                if ($outcome === TargetOutcome::PENDING) {
                    continue;
                }

                $measured++;
                $met += $outcome === TargetOutcome::MET ? 1 : 0;
            }
        }

        return ['met' => $met, 'measured' => $measured];
    }

    // ------------------------------------------------------------------ service credits

    /**
     * @return Collection<int, MspSlaCredit>
     */
    public function credits(?string $contractId): Collection
    {
        return MspSlaCredit::query()
            ->with('contract')
            ->when($contractId !== null && $contractId !== '', static fn (Builder $query) => $query->where('msp_contract_id', $contractId))
            ->orderByDesc('period_start')
            ->get();
    }

    /**
     * Computes (or recomputes, while still only computed) the service credit owed for the breached targets of the tickets opened in the period.
     */
    public function computeCredit(string $contractId, CarbonInterface $periodStart, CarbonInterface $periodEnd, ?string $userId): MspSlaCredit
    {
        $contract = MspContract::query()->with('slaMatrix')->findOrFail($contractId);
        $start = CarbonImmutable::instance($periodStart)->startOfDay();
        $end = CarbonImmutable::instance($periodEnd)->endOfDay();

        if ($end->lessThan($start)) {
            throw MspException::because('period_invalid');
        }

        $breaches = [];
        $detail = [];

        foreach (MspTicketSla::query()->where('msp_contract_id', $contract->id)->whereBetween('started_at', [$start, $end])->get() as $sla) {
            foreach ([
                ['frt', $sla->frt_outcome, $sla->frt_penalty_type, (string) $sla->getRawOriginal('frt_penalty_value')],
                ['resolution', $sla->resolution_outcome, $sla->resolution_penalty_type, (string) $sla->getRawOriginal('resolution_penalty_value')],
            ] as [$target, $outcome, $type, $value]) {
                if ($outcome === TargetOutcome::BREACHED) {
                    $breaches[] = ['type' => $type, 'value' => $value];
                    $detail[] = ['ticket_id' => (string) $sla->ticket_id, 'target' => $target, 'type' => $type->value, 'value' => (float) $value];
                }
            }
        }

        $cap = $contract->slaMatrix?->getRawOriginal('penalty_cap_percent');
        $amounts = $this->penalties->calculate($breaches, (string) ($contract->getAttributes()['monthly_fee'] ?? '0'), $cap !== null ? (string) $cap : null);

        $credit = MspSlaCredit::query()->firstOrNew(['msp_contract_id' => (string) $contract->id, 'period_start' => $start->toDateString(), 'period_end' => $end->toDateString()]);

        if ($credit->exists && $credit->status !== CreditStatus::COMPUTED) {
            return $credit;
        }

        $credit->fill([
            'breach_count' => count($breaches),
            'gross_amount' => $amounts['gross'],
            'cap_amount' => $amounts['cap'],
            'credit_amount' => $amounts['capped'],
            'status' => CreditStatus::COMPUTED,
            'detail' => ['breaches' => $detail],
            'created_by' => $credit->exists ? $credit->getAttribute('created_by') : $userId,
        ])->save();

        return $credit->load('contract');
    }

    /**
     * Stages the credit as a negative line of the next customer invoice.
     */
    public function applyCredit(string $creditId, ?string $userId): MspSlaCredit
    {
        $credit = MspSlaCredit::query()->with('contract')->findOrFail($creditId);

        if ($credit->status !== CreditStatus::COMPUTED) {
            return $credit;
        }

        return DB::transaction(function () use ($credit, $userId): MspSlaCredit {
            $contract = $credit->contract;
            $net = Decimal::isPositive((string) $credit->getRawOriginal('credit_amount'))
                ? $this->lines->stageAmount(BillingLineKind::SLA_CREDIT, 'sla-credit:'.$credit->id, [
                    'customer_id' => $contract->customer_id,
                    'description' => (string) __('msp_operations.billing.sla_credit', ['contract' => $contract->contract_number, 'from' => $credit->period_start->toDateString(), 'to' => $credit->period_end->toDateString()]),
                    'quantity' => '1',
                    'unit_price' => '-'.(string) $credit->getRawOriginal('credit_amount'),
                    'tax_rate' => (string) $contract->getRawOriginal('renewal_tax_rate'),
                    'currency' => (string) $contract->currency,
                    'period_start' => $credit->period_start->toDateString(),
                    'period_end' => $credit->period_end->toDateString(),
                    'msp_contract_id' => (string) $contract->id,
                ], '-'.(string) $credit->getRawOriginal('credit_amount'), $userId)
                : null;

            $credit->forceFill(['status' => CreditStatus::APPLIED, 'billing_line_id' => $net?->id, 'updated_by' => $userId])->save();

            return $credit;
        });
    }

    public function waiveCredit(string $creditId, ?string $userId): MspSlaCredit
    {
        $credit = MspSlaCredit::query()->with('contract')->findOrFail($creditId);

        if ($credit->status === CreditStatus::COMPUTED) {
            $credit->forceFill(['status' => CreditStatus::WAIVED, 'updated_by' => $userId])->save();
        }

        return $credit;
    }

    // ------------------------------------------------------------------ internals

    public function meter(MspTicketSla $sla): ElapsedMeter
    {
        if (! $sla->uses_business_hours) {
            return new WallClockMeter;
        }

        $calendarId = $sla->matrix?->business_hours_calendar_id;
        $calendar = $calendarId !== null
            ? BusinessHoursCalendar::query()->find($calendarId)
            : BusinessHoursCalendar::query()->where('is_active', true)->orderBy('created_at')->first();

        return $calendar === null ? new WallClockMeter : new BusinessHoursMeter($this->clock, $calendar);
    }

    /**
     * @return list<array{from: CarbonImmutable, to: CarbonImmutable|null}>
     */
    private function pausesOf(MspTicketSla $sla): array
    {
        $pauses = [];

        foreach ((array) $sla->pauses as $pause) {
            $pauses[] = [
                'from' => CarbonImmutable::parse((string) $pause['from']),
                'to' => ! empty($pause['to']) ? CarbonImmutable::parse((string) $pause['to']) : null,
            ];
        }

        return $pauses;
    }

    /**
     * @param  list<array{from: CarbonImmutable, to: CarbonImmutable|null}>  $pauses
     * @return list<array{from: string, to: string|null}>
     */
    private function encodePauses(array $pauses): array
    {
        return array_map(static fn (array $pause): array => ['from' => $pause['from']->toIso8601String(), 'to' => $pause['to']?->toIso8601String()], $pauses);
    }

    /**
     * @param  list<array{from: CarbonImmutable, to: CarbonImmutable|null}>  $pauses
     */
    private function openPauseIndex(array $pauses): ?int
    {
        foreach ($pauses as $index => $pause) {
            if ($pause['to'] === null) {
                return $index;
            }
        }

        return null;
    }
}
