<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\AttendanceTracking\Application\Commands\EvaluateDailyLaborLawComplianceCommand;
use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Application\Dto\ClockOutcome;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Application\Services\AttendanceSettingService;
use Modules\AttendanceTracking\Application\Services\TimeEntryAuditLogService;
use Modules\AttendanceTracking\Domain\Enums\AuditLogAction;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\GeofenceEnforcementMode;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TimeEntryStatus;
use Modules\AttendanceTracking\Domain\Enums\TimesheetStatus;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Domain\Services\GeofenceVerificationService;
use Modules\AttendanceTracking\Domain\ValueObjects\GeofenceMatch;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\DailyAttendanceTimesheet;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

/**
 * Writes a punch to the immutable log. It checks that the punch fits the shift (a clock out needs an open shift, a break end needs a break),
 * that the recording regime of the employee allows it (a simplified or waived employee records the daily duration, never punches), that the
 * day is not closed for payroll, and verifies the position against the geofences at this instant only. A repeat of a punch that already exists
 * (a double tap, a retried terminal batch) returns the first one. After the write the day is evaluated against the labour law.
 */
final class RecordAttendanceClockInOutHandler
{
    private const int FUTURE_TOLERANCE_SECONDS = 300;

    public function __construct(
        private readonly AttendanceDirectory $directory,
        private readonly GeofenceVerificationService $geofences,
        private readonly EvaluateDailyLaborLawComplianceHandler $evaluation,
        private readonly TenantContext $tenants,
        private readonly AttendanceSettingService $settings,
        private readonly TimeEntryAuditLogService $auditLogs,
    ) {}

    /**
     * @throws AttendanceException
     */
    public function handle(RecordAttendanceClockInOutCommand $command): ClockOutcome
    {
        return DB::transaction(function () use ($command): ClockOutcome {
            $employee = $this->directory->employee($command->employeeId);
            $profile = $this->directory->profile((string) $employee->id);
            $tenantId = (string) $this->tenants->getTenantId();
            $timezone = $profile->jurisdiction->timezone();
            $at = ($command->occurredAt ?? CarbonImmutable::now())->utc()->startOfSecond();

            if ($at->getTimestamp() > CarbonImmutable::now()->getTimestamp() + self::FUTURE_TOLERANCE_SECONDS) {
                throw AttendanceException::because('event_in_future');
            }

            $hash = $this->payloadHash($tenantId, $command, $at);
            $duplicate = AttendanceClockEvent::query()->where('raw_payload_hash', $hash)->first();

            if ($duplicate instanceof AttendanceClockEvent) {
                return new ClockOutcome($duplicate, true, $this->timesheetOf($duplicate));
            }

            $this->guardWorkMode($profile, $command->workMode);

            $state = $this->shiftState($command->employeeId, $at);
            $type = $command->eventType ?? $this->nextType($state['state']);
            $this->guardRegime($profile, $type);
            $workDate = $this->workDate($type, $state, $at, $timezone);
            $this->guardSequence($type, $state['state']);
            $this->guardOrder($command, $at);
            $this->guardClosedDay($command->employeeId, $workDate);

            $setting = $this->settings->get();
            $enforcementMode = $setting->geofence_enforcement_mode;
            // Italy (Art. 4 L. 300/1970, GDPR): the position of an employee is read at the punch only after the employee accepted the privacy notice.
            // A terminal at a site reads no position of the person, so it needs no consent.
            $positionConsented = $profile->jurisdiction !== Jurisdiction::Italy
                || $profile->gps_consent_accepted_at !== null
                || $command->terminalAtSite
                || $command->isManualCorrection;
            $trackingActive = $enforcementMode !== GeofenceEnforcementMode::Disabled;
            $match = $trackingActive && ($positionConsented || $command->terminalAtSite) ? $this->geofenceOf($command) : null;
            $capturesPosition = $trackingActive && $positionConsented && $command->workMode->capturesPosition();

            if (
                $enforcementMode === GeofenceEnforcementMode::StrictBlock
                && ! $command->isManualCorrection
                && $command->workMode === WorkMode::OnSiteOffice
                && $type !== ClockEventType::SimplifiedDailyEntry
                && VirtualGeofenceSite::query()->where('is_active', true)->exists()
            ) {
                if (! $positionConsented) {
                    throw AttendanceException::because('gps_consent_required');
                }

                $verified = $match !== null && ($match->withinGeofence || $match->wifiMatched);
                if (! $verified) {
                    throw AttendanceException::because('outside_geofence_blocked', [
                        'site_id' => $match?->siteId,
                        'distance_meters' => $match?->distanceMeters,
                    ]);
                }
            }

            $local = $at->setTimezone($timezone);
            $status = $command->isManualCorrection ? TimeEntryStatus::Rectified : $command->status;

            $event = AttendanceClockEvent::query()->create([
                'employee_id' => $command->employeeId,
                'work_date' => $workDate,
                'occurred_at' => $at,
                'timezone' => $timezone,
                'utc_offset_minutes' => intdiv($local->getOffset(), 60),
                'event_type' => $type,
                'work_mode' => $command->workMode,
                'channel' => $command->channel,
                'duration_minutes' => $command->durationMinutes,
                'geo_latitude' => $capturesPosition ? $command->latitude : null,
                'geo_longitude' => $capturesPosition ? $command->longitude : null,
                'geo_accuracy_meters' => $capturesPosition && $command->latitude !== null ? $command->accuracyMeters : null,
                'virtual_geofence_site_id' => $match?->siteId,
                'is_within_geofence' => $match?->withinGeofence,
                'wifi_ssid_matched' => $match->wifiMatched ?? false,
                'badge_or_device_identifier' => $command->badgeOrDeviceIdentifier,
                'is_manual_correction' => $command->isManualCorrection,
                'correction_request_id' => $command->correctionRequestId,
                'anomaly_reason' => $command->anomalyReason,
                'raw_payload_hash' => $hash,
                'recorded_by_user_id' => $command->recordedByUserId,
                'ip_address' => $command->ipAddress,
                'device_info' => $command->deviceInfo,
                'notes' => $command->notes,
                'status' => $status,
            ]);

            $this->auditLogs->record(
                employeeId: $command->employeeId,
                action: $command->isManualCorrection ? AuditLogAction::Rectified : AuditLogAction::Created,
                timeEntryId: (string) $event->id,
                oldValues: null,
                newValues: [
                    'work_date' => $workDate,
                    'occurred_at' => $at->toIso8601String(),
                    'event_type' => $type->value,
                    'work_mode' => $command->workMode->value,
                    'channel' => $command->channel->value,
                    'is_within_geofence' => $match?->withinGeofence,
                    'status' => $status->value,
                ],
                reason: $command->isManualCorrection ? ($command->auditReason ?? $command->anomalyReason ?? 'manual_correction') : $command->auditReason,
                performedByUserId: $command->recordedByUserId,
                ipAddress: $command->ipAddress,
                userAgent: $command->userAgent,
            );

            $sheets = $this->evaluation->handle(new EvaluateDailyLaborLawComplianceCommand($command->employeeId, CarbonImmutable::parse($workDate, 'UTC')));
            $sheet = collect($sheets)->first(static fn (DailyAttendanceTimesheet $candidate): bool => $candidate->work_date->format('Y-m-d') === $workDate);

            return new ClockOutcome($event, false, $sheet);
        });
    }

    /**
     * The state of the shift just before an instant, read from the last punch of the employee: working, on a break or out. A shift that has been
     * open for longer than the maximum is a forgotten clock out and counts as out.
     *
     * @return array{state: string, workDate: string|null}
     */
    public function shiftState(string $employeeId, CarbonImmutable $at): array
    {
        $last = AttendanceClockEvent::query()->where('employee_id', $employeeId)->where('occurred_at', '<=', $at)
            ->orderByDesc('occurred_at')->orderByDesc('id')->first();

        if (! $last instanceof AttendanceClockEvent) {
            return ['state' => 'out', 'workDate' => null];
        }

        $state = match ($last->event_type) {
            ClockEventType::ClockIn, ClockEventType::BreakEnd => 'working',
            ClockEventType::BreakStart => 'break',
            default => 'out',
        };

        if ($state !== 'out' && $at->getTimestamp() - $last->occurred_at->getTimestamp() > EvaluateDailyLaborLawComplianceHandler::MAXIMUM_SHIFT_MINUTES * 60) {
            return ['state' => 'out', 'workDate' => null];
        }

        return ['state' => $state, 'workDate' => $state === 'out' ? null : $last->work_date->format('Y-m-d')];
    }

    private function nextType(string $state): ClockEventType
    {
        return $state === 'out' ? ClockEventType::ClockIn : ClockEventType::ClockOut;
    }

    /**
     * @param  array{state: string, workDate: string|null}  $state
     */
    private function workDate(ClockEventType $type, array $state, CarbonImmutable $at, string $timezone): string
    {
        if (in_array($type, [ClockEventType::BreakStart, ClockEventType::BreakEnd, ClockEventType::ClockOut], true) && $state['workDate'] !== null) {
            return $state['workDate'];
        }

        return $at->setTimezone($timezone)->format('Y-m-d');
    }

    private function guardWorkMode(EmployeeAttendanceProfile $profile, WorkMode $mode): void
    {
        if ($mode === WorkMode::RemoteSmartWorking && ! $profile->allow_remote_smart_working) {
            throw AttendanceException::because('remote_not_allowed');
        }
    }

    private function guardRegime(EmployeeAttendanceProfile $profile, ClockEventType $type): void
    {
        $regime = $profile->effectiveRegime();

        if ($type === ClockEventType::SimplifiedDailyEntry) {
            if ($regime !== SecoRegime::SimplifiedArt73b && $regime !== SecoRegime::WaiverArt73a) {
                throw AttendanceException::because('daily_entry_not_allowed');
            }

            return;
        }

        if ($regime === SecoRegime::SimplifiedArt73b || $regime === SecoRegime::WaiverArt73a) {
            throw AttendanceException::because('punches_not_allowed', ['regime' => $regime->value]);
        }
    }

    private function guardSequence(ClockEventType $type, string $state): void
    {
        $valid = match ($type) {
            ClockEventType::ClockIn => $state === 'out',
            ClockEventType::BreakStart => $state === 'working',
            ClockEventType::BreakEnd => $state === 'break',
            ClockEventType::ClockOut => $state !== 'out',
            ClockEventType::SimplifiedDailyEntry => true,
        };

        if (! $valid) {
            throw AttendanceException::because($type === ClockEventType::ClockIn ? 'already_clocked_in' : 'no_open_shift', ['event_type' => $type->value, 'state' => $state]);
        }
    }

    private function guardOrder(RecordAttendanceClockInOutCommand $command, CarbonImmutable $at): void
    {
        if ($command->isManualCorrection || $command->eventType === ClockEventType::SimplifiedDailyEntry) {
            return;
        }

        $last = AttendanceClockEvent::query()->where('employee_id', $command->employeeId)->where('event_type', '!=', ClockEventType::SimplifiedDailyEntry->value)->orderByDesc('occurred_at')->first();

        if ($last instanceof AttendanceClockEvent && $last->occurred_at->getTimestamp() > $at->getTimestamp()) {
            throw AttendanceException::because('event_out_of_order');
        }
    }

    private function guardClosedDay(string $employeeId, string $workDate): void
    {
        $closed = DailyAttendanceTimesheet::query()->where('employee_id', $employeeId)->where('work_date', $workDate)->where('status', TimesheetStatus::ClosedForPayroll->value)->exists();

        if ($closed) {
            throw AttendanceException::because('period_closed', ['work_date' => $workDate], 409);
        }
    }

    private function geofenceOf(RecordAttendanceClockInOutCommand $command): ?GeofenceMatch
    {
        if ($command->terminalAtSite && $command->siteId !== null) {
            return new GeofenceMatch($command->siteId, true, false, 0);
        }

        $hasInput = ($command->latitude !== null && $command->longitude !== null) || ($command->wifiSsid !== null && trim($command->wifiSsid) !== '');

        if (! $hasInput || ! $command->workMode->capturesPosition()) {
            return null;
        }

        $sites = VirtualGeofenceSite::query()->where('is_active', true)->get()->map(static fn (VirtualGeofenceSite $site) => $site->snapshot())->all();

        return $this->geofences->verify($sites, $command->latitude, $command->longitude, $command->wifiSsid, $command->siteId);
    }

    /**
     * The digest of what identifies the punch: the same swipe sent twice has the same digest. A swipe that leaves the direction to the handler
     * hashes the marker "auto", so a retry after the first one was stored is still recognised.
     */
    private function payloadHash(string $tenantId, RecordAttendanceClockInOutCommand $command, CarbonImmutable $at): string
    {
        return hash('sha256', (string) json_encode([
            $tenantId,
            $command->employeeId,
            $command->eventType->value ?? 'auto',
            $at->format('Y-m-d\TH:i:s'),
            $command->channel->value,
            $command->externalId ?? $command->badgeOrDeviceIdentifier ?? '',
            $command->durationMinutes,
            $command->isManualCorrection ? $command->correctionRequestId : null,
        ]));
    }

    private function timesheetOf(AttendanceClockEvent $event): ?DailyAttendanceTimesheet
    {
        return DailyAttendanceTimesheet::query()->where('employee_id', $event->employee_id)->where('work_date', $event->work_date->format('Y-m-d'))->first();
    }
}
