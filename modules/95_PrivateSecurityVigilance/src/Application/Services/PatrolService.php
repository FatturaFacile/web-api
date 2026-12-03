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
use Modules\PrivateSecurityVigilance\Domain\Enums\ScanStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Domain\Services\PatrolScanEvaluator;
use Modules\PrivateSecurityVigilance\Domain\Services\PatrolSchedule;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\NfcCheckpointScan;
use Modules\PrivateSecurityVigilance\Models\PatrolTour;
use Modules\PrivateSecurityVigilance\Models\PatrolTourCheckpoint;

/**
 * Patrol tours with their ordered NFC checkpoints, the append-only scan log (live or synced later from an offline terminal) and the detection of the
 * checkpoints that nobody scanned within the tolerance window.
 */
final class PatrolService
{
    public function __construct(
        private readonly TenantContext $tenant,
        private readonly PatrolScanEvaluator $evaluator,
        private readonly PatrolSchedule $schedule,
        private readonly AlertService $alerts,
        private readonly AuditLedgerInterface $audit,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, PatrolTour>
     */
    public function listTours(array $filters, int $perPage): LengthAwarePaginator
    {
        return PatrolTour::query()->with(['site', 'checkpoints' => static fn ($query) => $query->orderBy('sequence_order')])
            ->when(isset($filters['site_id']), static fn ($query) => $query->where('site_id', (string) $filters['site_id']))
            ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderBy('tour_code')
            ->paginate($perPage);
    }

    /**
     * @throws PrivateSecurityException tour_not_found
     */
    public function findTour(string $id): PatrolTour
    {
        return PatrolTour::query()->with(['site', 'checkpoints' => static fn ($query) => $query->orderBy('sequence_order')])->find($id) ?? throw PrivateSecurityException::because('tour_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createTour(array $data): PatrolTour
    {
        return DB::transaction(function () use ($data): PatrolTour {
            $checkpoints = $data['checkpoints'] ?? [];
            unset($data['checkpoints']);
            $tour = PatrolTour::query()->create($data + ['tenant_id' => (string) $this->tenant->getTenantId()]);
            $this->syncCheckpoints($tour, $checkpoints);

            return $tour->load(['site', 'checkpoints']);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateTour(string $id, array $data): PatrolTour
    {
        $tour = $this->findTour($id);

        return DB::transaction(function () use ($tour, $data): PatrolTour {
            $checkpoints = $data['checkpoints'] ?? null;
            unset($data['checkpoints']);
            $tour->fill($data)->save();

            if (is_array($checkpoints)) {
                $this->syncCheckpoints($tour, $checkpoints);
            }

            return $tour->refresh()->load(['site', 'checkpoints']);
        });
    }

    /**
     * @throws PrivateSecurityException tour_in_use
     */
    public function deleteTour(string $id): void
    {
        $tour = $this->findTour($id);

        if (GuardShiftSchedule::query()->where('patrol_tour_id', $tour->id)->whereIn('shift_status', [ShiftStatus::PLANNED->value, ShiftStatus::CONFIRMED->value, ShiftStatus::IN_PROGRESS->value])->exists()) {
            throw PrivateSecurityException::because('tour_in_use', [], 409);
        }

        $tour->delete();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, NfcCheckpointScan>
     */
    public function scanLog(array $filters, int $perPage): LengthAwarePaginator
    {
        return NfcCheckpointScan::query()->with(['checkpoint', 'securityGuard'])
            ->when(isset($filters['guard_shift_schedule_id']), static fn ($query) => $query->where('guard_shift_schedule_id', (string) $filters['guard_shift_schedule_id']))
            ->when(isset($filters['patrol_tour_id']), static fn ($query) => $query->where('patrol_tour_id', (string) $filters['patrol_tour_id']))
            ->when(isset($filters['security_guard_id']), static fn ($query) => $query->where('security_guard_id', (string) $filters['security_guard_id']))
            ->when(isset($filters['scan_status']), static fn ($query) => $query->where('scan_status', (string) $filters['scan_status']))
            ->when(isset($filters['from']), static fn ($query) => $query->where('scanned_at', '>=', Carbon::parse((string) $filters['from'])->startOfDay()))
            ->when(isset($filters['to']), static fn ($query) => $query->where('scanned_at', '<=', Carbon::parse((string) $filters['to'])->endOfDay()))
            ->orderByDesc('scanned_at')
            ->paginate($perPage);
    }

    /**
     * Records a batch of scans (a single live scan is a batch of one, an offline terminal sends everything it captured). The scans are processed in the
     * order they were taken, so the sequence check follows the real walk. A scan that cannot be stored is reported in `errors`, the others are kept; a scan
     * sent twice (same client reference) is answered with the stored one.
     *
     * @param  list<array<string, mixed>>  $scans
     * @return array{scans: list<NfcCheckpointScan>, errors: list<array{index: int, code: string}>}
     */
    public function recordScans(array $scans, ?string $userId): array
    {
        $order = array_keys($scans);
        usort($order, static fn (int $a, int $b): int => strcmp((string) ($scans[$a]['scanned_at'] ?? ''), (string) ($scans[$b]['scanned_at'] ?? '')));
        $stored = [];
        $errors = [];

        foreach ($order as $index) {
            try {
                $stored[$index] = DB::transaction(fn (): NfcCheckpointScan => $this->recordOne($scans[$index], $userId));
            } catch (PrivateSecurityException $exception) {
                $errors[] = ['index' => $index, 'code' => $exception->errorCode()];
            }
        }

        ksort($stored);
        sort($errors);

        return ['scans' => array_values($stored), 'errors' => $errors];
    }

    /**
     * Creates a missed scan (and a high alert) for every checkpoint whose tolerance window is over without a scan, on the shifts of today.
     * Idempotent: a checkpoint already reported (or scanned) is skipped.
     *
     * @return list<NfcCheckpointScan>
     */
    public function evaluateMissed(?Carbon $now = null): array
    {
        $now ??= now();
        $created = [];

        $shifts = GuardShiftSchedule::query()->with(['tour.checkpoints', 'securityGuard'])
            ->whereNotNull('patrol_tour_id')
            ->whereIn('shift_status', [ShiftStatus::CONFIRMED->value, ShiftStatus::IN_PROGRESS->value, ShiftStatus::COMPLETED->value])
            ->where('scheduled_start_at', '<=', $now)
            ->where('scheduled_end_at', '>=', $now->copy()->subDay())
            ->get();

        foreach ($shifts as $shift) {
            $tour = $shift->tour;

            if ($tour === null) {
                continue;
            }

            $scanned = NfcCheckpointScan::query()->where('guard_shift_schedule_id', $shift->id)->pluck('patrol_tour_checkpoint_id')->map(static fn ($id): string => (string) $id)->all();

            foreach ($tour->checkpoints->sortBy('sequence_order') as $checkpoint) {
                $expected = $this->schedule->expectedAt($shift->scheduled_start_at->toImmutable(), $tour->scheduled_start_time, $checkpoint->expected_offset_minutes);
                $deadline = $expected->modify('+'.$tour->tolerance_minutes.' minutes');

                if ($deadline >= $now || in_array((string) $checkpoint->id, $scanned, true)) {
                    continue;
                }

                $created[] = $this->recordMissed($shift, $checkpoint, Carbon::instance($deadline));
            }
        }

        return $created;
    }

    /**
     * Live progress of the patrol of a shift: every checkpoint with its latest scan.
     *
     * @return list<array<string, mixed>>
     */
    public function progress(GuardShiftSchedule $shift): array
    {
        $tour = $shift->tour;

        if ($tour === null) {
            return [];
        }

        $scans = NfcCheckpointScan::query()->where('guard_shift_schedule_id', $shift->id)->orderBy('created_at')->get()->groupBy('patrol_tour_checkpoint_id');
        $rows = [];

        foreach ($tour->checkpoints()->orderBy('sequence_order')->get() as $checkpoint) {
            $last = $scans->get((string) $checkpoint->id)?->last();
            $rows[] = [
                'checkpoint_id' => (string) $checkpoint->id,
                'sequence_order' => $checkpoint->sequence_order,
                'checkpoint_name' => $checkpoint->checkpoint_name,
                'scan_status' => $last?->scan_status->value,
                'scanned_at' => $last?->scanned_at?->toIso8601String(),
                'expected_at' => $this->schedule->expectedAt($shift->scheduled_start_at->toImmutable(), $tour->scheduled_start_time, $checkpoint->expected_offset_minutes)->format(DATE_ATOM),
            ];
        }

        return $rows;
    }

    /**
     * @param  array<string, mixed>  $scan
     *
     * @throws PrivateSecurityException shift_not_found, shift_without_tour, shift_not_active, unknown_checkpoint
     */
    private function recordOne(array $scan, ?string $userId): NfcCheckpointScan
    {
        $reference = isset($scan['client_reference']) ? (string) $scan['client_reference'] : null;

        if ($reference !== null) {
            $existing = NfcCheckpointScan::query()->where('client_reference', $reference)->first();

            if ($existing !== null) {
                return $existing;
            }
        }

        $shift = GuardShiftSchedule::query()->with(['tour.checkpoints'])->find($scan['guard_shift_schedule_id']) ?? throw PrivateSecurityException::because('shift_not_found', [], 404);
        $tour = $shift->tour ?? throw PrivateSecurityException::because('shift_without_tour', [], 409);

        if (in_array($shift->shift_status, [ShiftStatus::CANCELLED, ShiftStatus::MISSED], true)) {
            throw PrivateSecurityException::because('shift_not_active', [], 409);
        }

        $uid = (string) ($scan['scanned_nfc_uid'] ?? $scan['qr_code'] ?? '');
        $checkpoint = $tour->checkpoints->first(static fn (PatrolTourCheckpoint $candidate): bool => $uid !== '' && (strcasecmp($candidate->nfc_tag_uid, $uid) === 0 || ($candidate->qr_fallback_code !== null && strcasecmp($candidate->qr_fallback_code, $uid) === 0)))
            ?? throw PrivateSecurityException::because('unknown_checkpoint', ['uid' => $uid]);

        $scannedAt = Carbon::parse($scan['scanned_at']);
        $lastValid = NfcCheckpointScan::query()->where('guard_shift_schedule_id', $shift->id)->where('sequence_valid', true)->where('scan_status', '!=', ScanStatus::MISSED->value)
            ->with('checkpoint')->get()->map(static fn (NfcCheckpointScan $row): int => (int) ($row->checkpoint->sequence_order ?? 0))->max();

        $result = $this->evaluator->evaluate(
            $checkpoint->sequence_order,
            $lastValid,
            $tour->checkpoints->pluck('sequence_order')->map(static fn ($order): int => (int) $order)->all(),
            $scannedAt->toImmutable(),
            $this->schedule->expectedAt($shift->scheduled_start_at->toImmutable(), $tour->scheduled_start_time, $checkpoint->expected_offset_minutes),
            $tour->tolerance_minutes,
            $checkpoint->latitude,
            $checkpoint->longitude,
            $checkpoint->geofence_radius_meters,
            isset($scan['latitude']) ? (float) $scan['latitude'] : null,
            isset($scan['longitude']) ? (float) $scan['longitude'] : null,
        );

        $notes = trim((string) ($scan['anomaly_notes'] ?? ''));

        if ($checkpoint->mandatory_photo && empty($scan['photo_evidence_path'])) {
            $notes = trim($notes."\n[photo_missing]");
        }

        $row = NfcCheckpointScan::query()->create([
            'tenant_id' => (string) $this->tenant->getTenantId(),
            'patrol_tour_id' => (string) $tour->id,
            'guard_shift_schedule_id' => (string) $shift->id,
            'patrol_tour_checkpoint_id' => (string) $checkpoint->id,
            'security_guard_id' => (string) $shift->security_guard_id,
            'client_reference' => $reference,
            'scanned_nfc_uid' => $uid,
            'scanned_at' => $scannedAt,
            'synced_at' => now(),
            'latitude' => $scan['latitude'] ?? null,
            'longitude' => $scan['longitude'] ?? null,
            'gps_distance_meters' => $result['gps_distance_meters'],
            'sequence_valid' => $result['sequence_valid'],
            'within_time_window' => $result['within_time_window'],
            'scan_status' => $result['scan_status']->value,
            'anomaly_notes' => $notes === '' ? null : $notes,
            'photo_evidence_path' => $scan['photo_evidence_path'] ?? null,
        ]);

        $this->audit->record('NFC_SCAN_RECORDED', $row, null, ['scan_status' => $result['scan_status']->value, 'checkpoint_id' => (string) $checkpoint->id, 'recorded_by' => $userId], AlertService::MODULE_CODE);

        if ($result['scan_status'] === ScanStatus::OUT_OF_SEQUENCE) {
            $this->alerts->raise(
                AlertType::OUT_OF_SEQUENCE_SCAN,
                AlertSeverity::MEDIUM,
                'PRIVATE_SECURITY.ALERT.OUT_OF_SEQUENCE_SCAN',
                $checkpoint->checkpoint_name,
                ['shift_id' => (string) $shift->id, 'guard_id' => (string) $shift->security_guard_id, 'checkpoint_id' => (string) $checkpoint->id, 'tour_code' => $tour->tour_code],
                'nfc_scan',
                (string) $row->id,
                'sequence:'.$row->id,
            );
        }

        return $row->load(['checkpoint', 'securityGuard']);
    }

    private function recordMissed(GuardShiftSchedule $shift, PatrolTourCheckpoint $checkpoint, Carbon $deadline): NfcCheckpointScan
    {
        $row = NfcCheckpointScan::query()->create([
            'tenant_id' => (string) $this->tenant->getTenantId(),
            'patrol_tour_id' => (string) $checkpoint->patrol_tour_id,
            'guard_shift_schedule_id' => (string) $shift->id,
            'patrol_tour_checkpoint_id' => (string) $checkpoint->id,
            'security_guard_id' => (string) $shift->security_guard_id,
            'scanned_at' => null,
            'synced_at' => now(),
            'sequence_valid' => false,
            'within_time_window' => false,
            'scan_status' => ScanStatus::MISSED->value,
            'anomaly_notes' => 'deadline '.$deadline->toIso8601String(),
        ]);

        $this->audit->record('NFC_CHECKPOINT_MISSED', $row, null, ['checkpoint_id' => (string) $checkpoint->id, 'deadline' => $deadline->toIso8601String()], AlertService::MODULE_CODE);
        $this->alerts->raise(
            AlertType::MISSED_PATROL_CHECKPOINT,
            AlertSeverity::HIGH,
            'PRIVATE_SECURITY.ALERT.MISSED_PATROL_CHECKPOINT',
            $checkpoint->checkpoint_name,
            ['shift_id' => (string) $shift->id, 'guard_id' => (string) $shift->security_guard_id, 'checkpoint_id' => (string) $checkpoint->id, 'sequence_order' => $checkpoint->sequence_order, 'deadline' => $deadline->toIso8601String()],
            'nfc_scan',
            (string) $row->id,
            'missed:'.$shift->id.':'.$checkpoint->id,
        );

        return $row;
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function syncCheckpoints(PatrolTour $tour, array $rows): void
    {
        $keep = [];

        foreach ($rows as $row) {
            $id = $row['id'] ?? null;
            unset($row['id']);
            $existing = is_string($id) ? PatrolTourCheckpoint::query()->where('patrol_tour_id', $tour->id)->find($id) : null;

            if ($existing !== null) {
                $existing->fill($row)->save();
                $keep[] = (string) $existing->id;

                continue;
            }

            $keep[] = (string) PatrolTourCheckpoint::query()->create($row + ['tenant_id' => (string) $this->tenant->getTenantId(), 'patrol_tour_id' => (string) $tour->id])->id;
        }

        if ($rows !== [] || $tour->wasRecentlyCreated === false) {
            PatrolTourCheckpoint::query()->where('patrol_tour_id', $tour->id)->whereNotIn('id', $keep)->get()->each->delete();
        }
    }
}
