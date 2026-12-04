<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertSeverity;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ContractStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Domain\Services\AlarmSlaCalculator;
use Modules\PrivateSecurityVigilance\Domain\Services\VigilanceBillingCalculator;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;
use Modules\PrivateSecurityVigilance\Models\Site;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;

/**
 * Digital alarm intervention reports: dispatch of a guard (credential check included), arrival, closing with the outcome and the evidence, and the
 * customer signature that seals the report. The SLA is measured at every step against the target of the contract.
 */
final class AlarmService
{
    public function __construct(
        private readonly TenantContext $tenant,
        private readonly AlarmSlaCalculator $sla,
        private readonly VigilanceBillingCalculator $billing,
        private readonly ComplianceService $compliance,
        private readonly AlertService $alerts,
        private readonly AuditLedgerInterface $audit,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, AlarmIntervention>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return AlarmIntervention::query()->with(['site', 'securityGuard', 'contract'])
            ->when(isset($filters['site_id']), static fn ($query) => $query->where('site_id', (string) $filters['site_id']))
            ->when(isset($filters['vigilance_contract_id']), static fn ($query) => $query->where('vigilance_contract_id', (string) $filters['vigilance_contract_id']))
            ->when(isset($filters['assigned_guard_id']), static fn ($query) => $query->where('assigned_guard_id', (string) $filters['assigned_guard_id']))
            ->when(isset($filters['alarm_type']), static fn ($query) => $query->where('alarm_type', (string) $filters['alarm_type']))
            ->when(isset($filters['outcome']), static fn ($query) => $query->where('outcome', (string) $filters['outcome']))
            ->when(($filters['status'] ?? null) === 'open', static fn ($query) => $query->whereNull('intervention_closed_at'))
            ->when(($filters['status'] ?? null) === 'closed', static fn ($query) => $query->whereNotNull('intervention_closed_at'))
            ->when(isset($filters['sla_met']), static fn ($query) => $query->where('sla_met', filter_var($filters['sla_met'], FILTER_VALIDATE_BOOLEAN)))
            ->when(isset($filters['from']), static fn ($query) => $query->where('alarm_received_at', '>=', Carbon::parse((string) $filters['from'])->startOfDay()))
            ->when(isset($filters['to']), static fn ($query) => $query->where('alarm_received_at', '<=', Carbon::parse((string) $filters['to'])->endOfDay()))
            ->orderByDesc('alarm_received_at')
            ->paginate($perPage);
    }

    /**
     * @throws PrivateSecurityException alarm_not_found
     */
    public function find(string $id): AlarmIntervention
    {
        return AlarmIntervention::query()->with(['site', 'securityGuard', 'contract'])->find($id) ?? throw PrivateSecurityException::because('alarm_not_found', [], 404);
    }

    /**
     * Receives an alarm; when a guard and a dispatch time are given the guard is dispatched at once.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException guard_not_found, guard_not_compliant
     */
    public function create(array $data, ?string $userId): AlarmIntervention
    {
        $guard = $this->guardOf($data['assigned_guard_id'] ?? null);

        if ($guard !== null) {
            $this->assertCanRespond($guard, Carbon::parse($data['alarm_received_at'])->toImmutable());
        }

        return DB::transaction(function () use ($data, $userId): AlarmIntervention {
            $site = isset($data['site_id']) ? Site::query()->find($data['site_id']) : null;
            $customerId = (string) ($data['customer_id'] ?? $site->customer_id ?? '');
            $contract = isset($data['vigilance_contract_id'])
                ? VigilanceContract::query()->find($data['vigilance_contract_id'])
                : $this->activeContract($customerId, $site?->id === null ? null : (string) $site->id);

            $alarm = AlarmIntervention::query()->create($data + [
                'tenant_id' => (string) $this->tenant->getTenantId(),
                'report_number' => $this->nextReportNumber(Carbon::parse($data['alarm_received_at'])),
                'customer_id' => $customerId !== '' ? $customerId : (string) $contract?->customer_id,
                'vigilance_contract_id' => $contract?->id,
                'dispatched_by_operator_id' => $userId,
            ]);

            return $this->measure($alarm->forceFill(['sla_target_minutes' => $contract?->sla_target_minutes]));
        });
    }

    /**
     * Updates the open report (a signed report is sealed).
     *
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException report_signed, guard_not_compliant
     */
    public function update(string $id, array $data): AlarmIntervention
    {
        $alarm = $this->find($id);
        $this->assertNotSealed($alarm);
        $guard = $this->guardOf($data['assigned_guard_id'] ?? null);

        if ($guard !== null && (string) $guard->id !== (string) $alarm->assigned_guard_id) {
            $this->assertCanRespond($guard, $alarm->alarm_received_at->toImmutable());
        }

        $alarm->fill($data);

        return $this->measure($alarm);
    }

    /**
     * @throws PrivateSecurityException report_signed, guard_not_found, guard_not_compliant
     */
    public function dispatch(string $id, string $guardId, ?string $dispatchedAt, ?string $shiftId, ?string $userId): AlarmIntervention
    {
        $alarm = $this->find($id);
        $this->assertNotSealed($alarm);
        $guard = $this->guardOf($guardId) ?? throw PrivateSecurityException::because('guard_not_found', [], 404);
        $this->assertCanRespond($guard, $alarm->alarm_received_at->toImmutable());

        $alarm->fill([
            'assigned_guard_id' => (string) $guard->id,
            'guard_dispatched_at' => $dispatchedAt === null ? now() : Carbon::parse($dispatchedAt),
            'guard_shift_schedule_id' => $shiftId,
            'dispatched_by_operator_id' => $userId ?? $alarm->dispatched_by_operator_id,
        ]);

        return $this->measure($alarm);
    }

    /**
     * @throws PrivateSecurityException report_signed, alarm_not_dispatched
     */
    public function arrive(string $id, ?string $arrivedAt): AlarmIntervention
    {
        $alarm = $this->find($id);
        $this->assertNotSealed($alarm);

        if ($alarm->guard_dispatched_at === null) {
            throw PrivateSecurityException::because('alarm_not_dispatched', [], 409);
        }

        $alarm->fill(['guard_arrived_at' => $arrivedAt === null ? now() : Carbon::parse($arrivedAt)]);

        return $this->measure($alarm);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException report_signed, alarm_not_arrived
     */
    public function close(string $id, array $data): AlarmIntervention
    {
        $alarm = $this->find($id);
        $this->assertNotSealed($alarm);

        if ($alarm->guard_arrived_at === null) {
            throw PrivateSecurityException::because('alarm_not_arrived', [], 409);
        }

        $closedAt = isset($data['intervention_closed_at']) ? Carbon::parse($data['intervention_closed_at']) : now();
        $alarm->fill($data)->forceFill(['intervention_closed_at' => $closedAt]);
        $alarm->billable_extra_callout = $this->isExtraCallout($alarm, $closedAt);

        return $this->measure($alarm);
    }

    /**
     * The customer signature seals the closed report: from now on it cannot change.
     *
     * @throws PrivateSecurityException report_signed, report_not_closed
     */
    public function sign(string $id, string $signature, string $signerName, ?string $userId): AlarmIntervention
    {
        $alarm = $this->find($id);
        $this->assertNotSealed($alarm);

        if ($alarm->intervention_closed_at === null) {
            throw PrivateSecurityException::because('report_not_closed', [], 409);
        }

        $alarm->forceFill(['customer_signature_data' => $signature, 'customer_signer_name' => $signerName, 'signed_at' => now()])->save();
        $this->audit->record('ALARM_REPORT_SIGNED', $alarm, null, ['report_number' => $alarm->report_number, 'signer' => $signerName, 'signed_at' => $alarm->signed_at?->toIso8601String(), 'recorded_by' => $userId], AlertService::MODULE_CODE);

        return $alarm->refresh()->load(['site', 'securityGuard', 'contract']);
    }

    private function assertNotSealed(AlarmIntervention $alarm): void
    {
        if ($alarm->signed_at !== null) {
            throw PrivateSecurityException::because('report_signed', [], 409);
        }
    }

    /**
     * Alarm response is an armed service for a GPG: a guard with a missing or lapsed document cannot be sent.
     */
    private function assertCanRespond(SecurityGuard $guard, \DateTimeImmutable $on): void
    {
        $this->compliance->assertEligible($guard, ServiceType::ALARM_STANDBY, $guard->qualification === QualificationType::ARMED_GPG, $on, 'alarm_dispatch');
    }

    private function guardOf(mixed $id): ?SecurityGuard
    {
        return is_string($id) && $id !== '' ? (SecurityGuard::query()->with('licenses')->find($id) ?? throw PrivateSecurityException::because('guard_not_found', [], 404)) : null;
    }

    private function activeContract(string $customerId, ?string $siteId): ?VigilanceContract
    {
        if ($customerId === '') {
            return null;
        }

        return VigilanceContract::query()->where('customer_id', $customerId)->where('status', ContractStatus::ACTIVE->value)
            ->when($siteId !== null, static fn ($query) => $query->where(static fn ($inner) => $inner->where('site_id', $siteId)->orWhereNull('site_id')))
            ->orderByRaw('CASE WHEN site_id IS NULL THEN 1 ELSE 0 END')
            ->first();
    }

    /**
     * Recomputes the response times and the SLA, saves, and raises the SLA breach alert once.
     */
    private function measure(AlarmIntervention $alarm): AlarmIntervention
    {
        $result = $this->sla->measure(
            $alarm->alarm_received_at->toImmutable(),
            $alarm->guard_dispatched_at?->toImmutable(),
            $alarm->guard_arrived_at?->toImmutable(),
            $alarm->sla_target_minutes ?? $alarm->contract?->sla_target_minutes,
        );
        $alarm->forceFill($result)->save();

        if ($result['sla_met'] === false) {
            $this->alerts->raise(
                AlertType::ALARM_SLA_BREACH,
                AlertSeverity::HIGH,
                'PRIVATE_SECURITY.ALERT.ALARM_SLA_BREACH',
                $alarm->report_number,
                ['alarm_id' => (string) $alarm->id, 'report_number' => $alarm->report_number, 'total_response_minutes' => $result['total_response_minutes'], 'sla_target_minutes' => $alarm->sla_target_minutes],
                'alarm_intervention',
                (string) $alarm->id,
                'sla:'.$alarm->id,
            );
        }

        return $alarm->refresh()->load(['site', 'securityGuard', 'contract']);
    }

    /**
     * Whether the callout exceeds the allowance of the contract in the billing period that contains the closing day.
     */
    private function isExtraCallout(AlarmIntervention $alarm, Carbon $closedAt): bool
    {
        $contract = $alarm->contract;

        if ($contract === null) {
            return false;
        }

        $period = $this->billing->periodContaining($contract->billing_cycle, $contract->start_date->toImmutable(), $closedAt->toImmutable());
        $earlier = AlarmIntervention::query()->where('vigilance_contract_id', $contract->id)->where('id', '!=', $alarm->id)
            ->whereBetween('intervention_closed_at', [$period['start']->setTime(0, 0), $period['end']->setTime(23, 59, 59)])
            ->where('intervention_closed_at', '<=', $closedAt)
            ->count();

        return $earlier >= $contract->included_free_callouts_per_period;
    }

    /**
     * Progressive report number per company and year: AL-2027-000001.
     */
    private function nextReportNumber(Carbon $received): string
    {
        $prefix = (string) config('private_security_vigilance.alarm.report_prefix').'-'.$received->format('Y').'-';
        $last = AlarmIntervention::withTrashed()->where('report_number', 'like', $prefix.'%')->lockForUpdate()->orderByDesc('report_number')->value('report_number');
        $next = $last === null ? 1 : ((int) substr((string) $last, strlen($prefix))) + 1;

        return $prefix.str_pad((string) $next, 6, '0', STR_PAD_LEFT);
    }
}
