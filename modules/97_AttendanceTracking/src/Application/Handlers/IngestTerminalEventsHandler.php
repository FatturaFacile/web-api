<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Handlers;

use Carbon\CarbonImmutable;
use Modules\AttendanceTracking\Application\Commands\IngestTerminalEventsCommand;
use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Throwable;

/**
 * Ingests the swipes of a kiosk or hardware terminal. Every swipe is judged on its own: a rejected swipe (unknown badge, closed day, a clock out
 * without a shift) never stops the others, and a retried swipe comes back as a duplicate. The swipes are written in time order.
 */
final class IngestTerminalEventsHandler
{
    public function __construct(private readonly RecordAttendanceClockInOutHandler $recorder) {}

    /**
     * @return list<array{external_id: string|null, status: string, code: string|null, event_id: string|null, employee_id: string|null, event_type: string|null}>
     */
    public function handle(IngestTerminalEventsCommand $command): array
    {
        $swipes = [];

        foreach ($command->events as $index => $swipe) {
            $swipes[] = ['index' => $index, 'swipe' => $swipe, 'at' => $this->instant($swipe['occurred_at'])];
        }

        usort($swipes, static fn (array $a, array $b): int => [$a['at'], $a['index']] <=> [$b['at'], $b['index']]);

        $results = [];

        foreach ($swipes as $entry) {
            $swipe = $entry['swipe'];
            $results[$entry['index']] = $this->process($command, $swipe, $entry['at']);
        }

        ksort($results);

        return array_values($results);
    }

    /**
     * @param  array{external_id: string|null, badge_identifier: string, event_type: string|null, occurred_at: string|null, work_mode: string|null}  $swipe
     * @return array{external_id: string|null, status: string, code: string|null, event_id: string|null, employee_id: string|null, event_type: string|null}
     */
    private function process(IngestTerminalEventsCommand $command, array $swipe, ?CarbonImmutable $at): array
    {
        $rejected = static fn (string $code, ?string $employeeId = null): array => [
            'external_id' => $swipe['external_id'], 'status' => 'rejected', 'code' => $code, 'event_id' => null, 'employee_id' => $employeeId, 'event_type' => null,
        ];

        $profile = EmployeeAttendanceProfile::query()->where('badge_identifier', $swipe['badge_identifier'])->first();

        if (! $profile instanceof EmployeeAttendanceProfile) {
            return $rejected('badge_unknown');
        }

        $type = $swipe['event_type'] === null || $swipe['event_type'] === '' ? null : ClockEventType::tryFrom($swipe['event_type']);
        $mode = $swipe['work_mode'] === null || $swipe['work_mode'] === '' ? WorkMode::OnSiteOffice : WorkMode::tryFrom($swipe['work_mode']);

        if (($swipe['event_type'] ?? '') !== '' && $type === null || $mode === null) {
            return $rejected('swipe_invalid', (string) $profile->employee_id);
        }

        try {
            $outcome = $this->recorder->handle(new RecordAttendanceClockInOutCommand(
                employeeId: (string) $profile->employee_id,
                eventType: $type,
                workMode: $mode,
                channel: $command->channel,
                occurredAt: $at,
                siteId: $command->siteId,
                badgeOrDeviceIdentifier: $swipe['badge_identifier'],
                externalId: $swipe['external_id'],
                terminalAtSite: true,
            ));
        } catch (AttendanceException $exception) {
            return $rejected($exception->errorCode(), (string) $profile->employee_id);
        } catch (Throwable) {
            return $rejected('swipe_failed', (string) $profile->employee_id);
        }

        return [
            'external_id' => $swipe['external_id'],
            'status' => $outcome->duplicate ? 'duplicate' : 'accepted',
            'code' => null,
            'event_id' => (string) $outcome->event->id,
            'employee_id' => (string) $profile->employee_id,
            'event_type' => $outcome->event->event_type->value,
        ];
    }

    private function instant(?string $value): ?CarbonImmutable
    {
        return $value === null || $value === '' ? null : CarbonImmutable::parse($value)->utc();
    }
}
