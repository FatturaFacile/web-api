<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Modules\AttendanceTracking\Application\Commands\RecordAttendanceClockInOutCommand;
use Modules\AttendanceTracking\Application\Commands\RecordSimplifiedDailyAttendanceCommand;
use Modules\AttendanceTracking\Application\Handlers\GetAttendanceStatusHandler;
use Modules\AttendanceTracking\Application\Handlers\RecordAttendanceClockInOutHandler;
use Modules\AttendanceTracking\Application\Handlers\RecordSimplifiedDailyAttendanceHandler;
use Modules\AttendanceTracking\Application\Queries\GetAttendanceStatusQuery;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\ClockRequest;
use Modules\AttendanceTracking\Http\Requests\SimplifiedDailyRequest;
use Modules\AttendanceTracking\Http\Resources\AttendanceStatusResource;
use Modules\AttendanceTracking\Http\Resources\ClockEventResource;
use Modules\AttendanceTracking\Http\Resources\GeofenceSiteResource;
use Modules\AttendanceTracking\Http\Resources\TimesheetResource;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;
use OpenApi\Attributes as OA;

/**
 * The clock of the signed-in employee: the state of the shift, the punches from web and mobile (position and Wi-Fi read at the punch only) and the
 * simplified daily entry. Mobile apps and kiosks call the same endpoints; hardware terminals use the terminal endpoints.
 */
final class ClockController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/attendance/status', operationId: 'attendanceStatus', summary: 'Shift state, live minutes, balances and telework quota of the employee (employee_id for the personnel office)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Status')])]
    public function status(AttendanceDirectory $directory, GetAttendanceStatusHandler $handler): JsonResponse
    {
        $employeeId = $this->employeeId($directory, request()->query('employee_id') === null ? null : (string) request()->query('employee_id'));

        return $this->successResponse(new AttendanceStatusResource($handler->handle(new GetAttendanceStatusQuery($employeeId))), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/attendance/sites', operationId: 'attendanceSitesActive', summary: 'Active geofence sites (name, position and radius) for the client side badge', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 200, description: 'Sites')])]
    public function sites(): JsonResponse
    {
        return $this->successResponse(GeofenceSiteResource::collection(VirtualGeofenceSite::query()->where('is_active', true)->orderBy('name')->get()), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/attendance/clock', operationId: 'attendanceClock', summary: 'Clock in, start or end a break, clock out (web, mobile app with position / QR / NFC payload)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 201, description: 'Punch recorded, with the timesheet of the day'), new OA\Response(response: 200, description: 'The punch was already recorded')])]
    public function clock(ClockRequest $request, AttendanceDirectory $directory, RecordAttendanceClockInOutHandler $handler): JsonResponse
    {
        $employeeId = (string) $directory->employeeOfUser($request->user())->id;
        $channel = ClockChannel::tryFrom((string) $request->input('channel', ClockChannel::Web->value)) ?? ClockChannel::Web;

        $outcome = $handler->handle(new RecordAttendanceClockInOutCommand(
            employeeId: $employeeId,
            eventType: ClockEventType::from((string) $request->validated('event_type')),
            workMode: WorkMode::from((string) $request->validated('work_mode')),
            channel: $channel,
            latitude: $request->filled('latitude') ? (float) $request->validated('latitude') : null,
            longitude: $request->filled('longitude') ? (float) $request->validated('longitude') : null,
            accuracyMeters: $request->filled('accuracy_meters') ? (int) $request->validated('accuracy_meters') : null,
            wifiSsid: $request->filled('wifi_ssid') ? (string) $request->validated('wifi_ssid') : null,
            siteId: $request->filled('virtual_geofence_site_id') ? (string) $request->validated('virtual_geofence_site_id') : null,
            badgeOrDeviceIdentifier: $request->filled('badge_or_device_identifier') ? (string) $request->validated('badge_or_device_identifier') : null,
            recordedByUserId: $this->userId(),
        ));

        $payload = ['event' => new ClockEventResource($outcome->event), 'duplicate' => $outcome->duplicate, 'timesheet' => $outcome->timesheet === null ? null : new TimesheetResource($outcome->timesheet)];

        return $outcome->duplicate
            ? $this->successResponse($payload, $this->message('clock_duplicate'))
            : $this->createdResponse($payload, $this->message('clock_recorded'));
    }

    #[OA\Post(path: '/api/v1/attendance/simplified-daily', operationId: 'attendanceSimplifiedDaily', summary: 'Daily duration entry of the simplified recording (art. 73b OLL 1) and of the waiver (art. 73a)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 201, description: 'Entry recorded, with the timesheet of the day')])]
    public function simplifiedDaily(SimplifiedDailyRequest $request, AttendanceDirectory $directory, RecordSimplifiedDailyAttendanceHandler $handler): JsonResponse
    {
        $outcome = $handler->handle(new RecordSimplifiedDailyAttendanceCommand(
            employeeId: (string) $directory->employeeOfUser($request->user())->id,
            workDate: CarbonImmutable::parse((string) $request->validated('work_date'), 'UTC')->startOfDay(),
            durationMinutes: (int) $request->validated('duration_minutes'),
            workMode: WorkMode::from((string) $request->validated('work_mode')),
            channel: ClockChannel::tryFrom((string) $request->input('channel', ClockChannel::Web->value)) ?? ClockChannel::Web,
            recordedByUserId: $this->userId(),
        ));

        return $this->createdResponse(
            ['event' => new ClockEventResource($outcome->event), 'duplicate' => $outcome->duplicate, 'timesheet' => $outcome->timesheet === null ? null : new TimesheetResource($outcome->timesheet)],
            $this->message('daily_entry_recorded'),
        );
    }
}
