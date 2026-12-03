<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Modules\AttendanceTracking\Application\Commands\IngestTerminalEventsCommand;
use Modules\AttendanceTracking\Application\Handlers\IngestTerminalEventsHandler;
use Modules\AttendanceTracking\Application\Services\TerminalAuthenticator;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Http\Requests\KioskClockRequest;
use Modules\AttendanceTracking\Http\Requests\TerminalEventsRequest;
use OpenApi\Attributes as OA;

/**
 * The endpoints of the kiosk tablets and of external hardware badge terminals. They carry no user: the terminal proves itself with the token of its
 * site in the X-Terminal-Token header ("<site id>.<secret>", issued by the personnel office). The position of the swipe is the site itself.
 */
final class TerminalController extends Controller
{
    use ApiResponse;

    private const array SECURITY = [['terminalToken' => []]];

    #[OA\Post(path: '/api/v1/attendance/terminals/events', operationId: 'attendanceTerminalEvents', summary: 'Batch ingestion of swipes from a hardware terminal (up to 500, idempotent by external_id)', security: self::SECURITY, tags: ['Attendance Terminals'], responses: [new OA\Response(response: 200, description: 'Result of each swipe: accepted, duplicate or rejected with a code')])]
    public function events(TerminalEventsRequest $request, TerminalAuthenticator $authenticator, IngestTerminalEventsHandler $handler): JsonResponse
    {
        $site = $authenticator->authenticate($request->header('X-Terminal-Token'));
        $results = $handler->handle(new IngestTerminalEventsCommand((string) $site->id, ClockChannel::HardwareTerminalApi, $this->swipes((array) $request->validated('events'))));

        return $this->successResponse($results, __('attendance_tracking.messages.terminal_processed'), 200, [
            'accepted' => count(array_filter($results, static fn (array $result): bool => $result['status'] === 'accepted')),
            'duplicates' => count(array_filter($results, static fn (array $result): bool => $result['status'] === 'duplicate')),
            'rejected' => count(array_filter($results, static fn (array $result): bool => $result['status'] === 'rejected')),
        ]);
    }

    #[OA\Post(path: '/api/v1/attendance/kiosk/clock', operationId: 'attendanceKioskClock', summary: 'One swipe at a department kiosk (badge, QR or NFC payload); the direction is optional', security: self::SECURITY, tags: ['Attendance Terminals'], responses: [new OA\Response(response: 200, description: 'Result of the swipe')])]
    public function kioskClock(KioskClockRequest $request, TerminalAuthenticator $authenticator, IngestTerminalEventsHandler $handler): JsonResponse
    {
        $site = $authenticator->authenticate($request->header('X-Terminal-Token'));
        $result = $handler->handle(new IngestTerminalEventsCommand((string) $site->id, ClockChannel::KioskBadgeNfcQr, $this->swipes([[
            'external_id' => $request->validated('external_id'),
            'badge_identifier' => $request->validated('badge_identifier'),
            'event_type' => $request->validated('event_type'),
            'work_mode' => $request->validated('work_mode'),
        ]])))[0];

        if ($result['status'] === 'rejected') {
            return $this->problemDetailsResponse((string) $result['code'], __('attendance_tracking.errors.'.$result['code']), 422, invalidParams: [$result]);
        }

        return $this->successResponse($result, $this->message($result['status'] === 'duplicate' ? 'clock_duplicate' : 'clock_recorded'));
    }

    /**
     * @param  array<int, array<string, mixed>>  $events
     * @return list<array{external_id: string|null, badge_identifier: string, event_type: string|null, occurred_at: string|null, work_mode: string|null}>
     */
    private function swipes(array $events): array
    {
        return array_values(array_map(static fn (array $event): array => [
            'external_id' => isset($event['external_id']) ? (string) $event['external_id'] : null,
            'badge_identifier' => (string) $event['badge_identifier'],
            'event_type' => isset($event['event_type']) ? (string) $event['event_type'] : null,
            'occurred_at' => isset($event['occurred_at']) ? (string) $event['occurred_at'] : null,
            'work_mode' => isset($event['work_mode']) ? (string) $event['work_mode'] : null,
        ], $events));
    }

    private function message(string $key): string
    {
        return __('attendance_tracking.messages.'.$key);
    }
}
