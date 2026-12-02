<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use App\Services\Tenancy\TenantContext;
use DateTimeInterface;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertSeverity;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertType;
use Modules\PrivateSecurityVigilance\Domain\Enums\AvailabilityStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;
use Modules\PrivateSecurityVigilance\Models\Site;

/**
 * H24 shift planning. Every creation, reassignment and start runs the guard compliance policy: a guard with a missing, expired, suspended or revoked
 * mandatory document cannot stand the shift, the whole list of violations is returned and the block is written to the audit ledger and the alert feed.
 */
final class ShiftService
{
    /** @var array<string, list<ShiftStatus>> */
    private const array TRANSITIONS = [
        'planned' => [ShiftStatus::CONFIRMED, ShiftStatus::IN_PROGRESS, ShiftStatus::MISSED, ShiftStatus::CANCELLED],
        'confirmed' => [ShiftStatus::IN_PROGRESS, ShiftStatus::MISSED, ShiftStatus::CANCELLED],
        'in_progress' => [ShiftStatus::COMPLETED],
        'completed' => [],
        'missed' => [],
        'cancelled' => [],
    ];

    public function __construct(
        private readonly TenantContext $tenant,
        private readonly ComplianceService $compliance,
        private readonly AlertService $alerts,
        private readonly AuditLedgerInterface $audit,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, GuardShiftSchedule>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return GuardShiftSchedule::query()
            ->with(['securityGuard', 'site', 'tour'])
            ->when(isset($filters['from']), static fn ($query) => $query->where('scheduled_end_at', '>=', Carbon::parse((string) $filters['from'])->startOfDay()))
            ->when(isset($filters['to']), static fn ($query) => $query->where('scheduled_start_at', '<=', Carbon::parse((string) $filters['to'])->endOfDay()))
            ->when(isset($filters['guard_id']), static fn ($query) => $query->where('security_guard_id', (string) $filters['guard_id']))
            ->when(isset($filters['site_id']), static fn ($query) => $query->where('site_id', (string) $filters['site_id']))
            ->when(isset($filters['service_type']), static fn ($query) => $query->where('service_type', (string) $filters['service_type']))
            ->when(isset($filters['shift_status']), static fn ($query) => $query->where('shift_status', (string) $filters['shift_status']))
            ->orderBy('scheduled_start_at')
            ->paginate($perPage);
    }

    /**
     * @throws PrivateSecurityException shift_not_found
     */
    public function find(string $id): GuardShiftSchedule
    {
        return GuardShiftSchedule::query()->with(['securityGuard', 'site', 'tour'])->find($id) ?? throw PrivateSecurityException::because('shift_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException guard_not_found, guard_not_compliant, shift_overlap
     */
    public function create(array $data): GuardShiftSchedule
    {
        $guard = SecurityGuard::query()->with('licenses')->find($data['security_guard_id']) ?? throw PrivateSecurityException::because('guard_not_found', [], 404);
        $start = Carbon::parse($data['scheduled_start_at'])->toImmutable();
        $end = Carbon::parse($data['scheduled_end_at'])->toImmutable();

        // Checked before the transaction: a refusal keeps its audit entry and its alert.
        $this->compliance->assertEligible($guard, ServiceType::from($data['service_type']), (bool) ($data['requires_armed_guard'] ?? false), $end, 'shift_create');

        return DB::transaction(function () use ($data, $guard, $start, $end): GuardShiftSchedule {
            $this->assertNoOverlap((string) $guard->id, $start, $end, null);

            return GuardShiftSchedule::query()->create($data + [
                'tenant_id' => (string) $this->tenant->getTenantId(),
                'customer_id' => $this->customerOfSite($data['site_id'] ?? null),
                'shift_status' => ShiftStatus::PLANNED->value,
            ]);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException shift_closed, guard_not_compliant, shift_overlap
     */
    public function update(string $id, array $data): GuardShiftSchedule
    {
        $shift = $this->find($id);

        if (in_array($shift->shift_status, [ShiftStatus::COMPLETED, ShiftStatus::MISSED, ShiftStatus::CANCELLED], true)) {
            throw PrivateSecurityException::because('shift_closed', [], 409);
        }

        $guardId = (string) ($data['security_guard_id'] ?? $shift->security_guard_id);
        $start = Carbon::parse($data['scheduled_start_at'] ?? $shift->scheduled_start_at)->toImmutable();
        $end = Carbon::parse($data['scheduled_end_at'] ?? $shift->scheduled_end_at)->toImmutable();
        $service = ServiceType::from((string) ($data['service_type'] ?? $shift->service_type->value));
        $armed = (bool) ($data['requires_armed_guard'] ?? $shift->requires_armed_guard);

        $guard = SecurityGuard::query()->with('licenses')->find($guardId) ?? throw PrivateSecurityException::because('guard_not_found', [], 404);
        $this->compliance->assertEligible($guard, $service, $armed, $end, $guardId !== (string) $shift->security_guard_id ? 'shift_reassign' : 'shift_update');

        return DB::transaction(function () use ($shift, $data, $guardId, $start, $end): GuardShiftSchedule {
            $this->assertNoOverlap($guardId, $start, $end, (string) $shift->id);
            $shift->fill($data)->save();

            return $shift->refresh()->load(['securityGuard', 'site', 'tour']);
        });
    }

    /**
     * @throws PrivateSecurityException shift_not_found, invalid_shift_transition, guard_not_compliant
     */
    public function transition(string $id, ShiftStatus $target, ?string $handoverNotes): GuardShiftSchedule
    {
        $shift = $this->find($id);

        if (! in_array($target, self::TRANSITIONS[$shift->shift_status->value], true)) {
            throw PrivateSecurityException::because('invalid_shift_transition', ['from' => $shift->shift_status->value, 'to' => $target->value], 409);
        }

        if ($target === ShiftStatus::IN_PROGRESS) {
            // A credential may have lapsed since the planning: the guard cannot go on duty.
            $this->compliance->assertEligible($shift->securityGuard, $shift->service_type, $shift->requires_armed_guard, $shift->scheduled_end_at->toImmutable(), 'shift_start');
        }

        DB::transaction(function () use ($shift, $target, $handoverNotes): void {
            $attributes = ['shift_status' => $target->value];

            if ($handoverNotes !== null) {
                $attributes['handover_notes'] = $handoverNotes;
            }

            if ($target === ShiftStatus::IN_PROGRESS) {
                $attributes['actual_start_at'] = now();
            }

            if ($target === ShiftStatus::COMPLETED) {
                $attributes['actual_end_at'] = now();
            }

            $shift->forceFill($attributes)->save();

            if (in_array($target, [ShiftStatus::IN_PROGRESS, ShiftStatus::COMPLETED], true)) {
                $shift->securityGuard->forceFill(['availability_status' => ($target === ShiftStatus::IN_PROGRESS ? AvailabilityStatus::ON_DUTY : AvailabilityStatus::AVAILABLE)->value])->save();
            }
        });

        return $shift->refresh()->load(['securityGuard', 'site', 'tour']);
    }

    /**
     * Panic button of the guard terminal: raises the critical man-down alert of the operations room.
     *
     * @throws PrivateSecurityException shift_not_in_progress, man_down_already_active
     */
    public function triggerManDown(string $id, ?string $userId): GuardShiftSchedule
    {
        $shift = $this->find($id);

        if ($shift->shift_status !== ShiftStatus::IN_PROGRESS) {
            throw PrivateSecurityException::because('shift_not_in_progress', [], 409);
        }

        if ($shift->man_down_alert_active) {
            throw PrivateSecurityException::because('man_down_already_active', [], 409);
        }

        $now = now();
        $shift->forceFill(['man_down_alert_active' => true, 'man_down_triggered_at' => $now, 'man_down_acknowledged_by' => null, 'man_down_acknowledged_at' => null])->save();
        $this->audit->record('MAN_DOWN_TRIGGERED', $shift, null, ['triggered_by' => $userId, 'guard_id' => (string) $shift->security_guard_id], AlertService::MODULE_CODE);
        $this->alerts->raise(
            AlertType::MAN_DOWN_EMERGENCY,
            AlertSeverity::CRITICAL,
            'PRIVATE_SECURITY.ALERT.MAN_DOWN_EMERGENCY',
            $shift->securityGuard->full_name,
            ['shift_id' => (string) $shift->id, 'guard_id' => (string) $shift->security_guard_id, 'site_id' => $shift->site_id, 'badge_number' => $shift->securityGuard->badge_number],
            'guard_shift',
            (string) $shift->id,
            'mandown:'.$shift->id.':'.$now->getTimestamp(),
        );

        return $shift->refresh()->load(['securityGuard', 'site', 'tour']);
    }

    /**
     * @throws PrivateSecurityException man_down_not_active
     */
    public function acknowledgeManDown(string $id, ?string $userId, ?string $notes): GuardShiftSchedule
    {
        $shift = $this->find($id);

        if (! $shift->man_down_alert_active) {
            throw PrivateSecurityException::because('man_down_not_active', [], 409);
        }

        $shift->forceFill(['man_down_alert_active' => false, 'man_down_acknowledged_by' => $userId, 'man_down_acknowledged_at' => now()])->save();
        $this->audit->record('MAN_DOWN_ACKNOWLEDGED', $shift, null, ['acknowledged_by' => $userId, 'notes' => $notes], AlertService::MODULE_CODE);
        $this->alerts->resolveFor('guard_shift', (string) $shift->id, AlertType::MAN_DOWN_EMERGENCY, $userId, $notes);

        return $shift->refresh()->load(['securityGuard', 'site', 'tour']);
    }

    /**
     * @throws PrivateSecurityException shift_not_found
     */
    public function delete(string $id): void
    {
        $shift = $this->find($id);

        if (! in_array($shift->shift_status, [ShiftStatus::PLANNED, ShiftStatus::CANCELLED], true)) {
            throw PrivateSecurityException::because('shift_closed', [], 409);
        }

        $shift->delete();
    }

    private function assertNoOverlap(string $guardId, DateTimeInterface $start, DateTimeInterface $end, ?string $ignoreId): void
    {
        $clash = GuardShiftSchedule::query()
            ->where('security_guard_id', $guardId)
            ->whereNotIn('shift_status', [ShiftStatus::CANCELLED->value, ShiftStatus::MISSED->value])
            ->where('scheduled_start_at', '<', $end)
            ->where('scheduled_end_at', '>', $start)
            ->when($ignoreId !== null, static fn ($query) => $query->where('id', '!=', $ignoreId))
            ->lockForUpdate()
            ->first();

        if ($clash !== null) {
            throw PrivateSecurityException::because('shift_overlap', ['shift_id' => (string) $clash->id]);
        }
    }

    private function customerOfSite(mixed $siteId): ?string
    {
        if (! is_string($siteId) || $siteId === '') {
            return null;
        }

        $customer = Site::query()->whereKey($siteId)->value('customer_id');

        return $customer === null ? null : (string) $customer;
    }
}
