<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Modules\AttendanceTracking\Application\Commands\RecordManualAttendanceEntryCommand;
use Modules\AttendanceTracking\Application\Handlers\RecordManualAttendanceEntryHandler;
use Modules\AttendanceTracking\Application\Services\AttendanceDirectory;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Http\Controllers\Concerns\InteractsWithAttendance;
use Modules\AttendanceTracking\Http\Requests\ManualEntryRequest;
use Modules\AttendanceTracking\Http\Resources\ClockEventResource;
use Modules\AttendanceTracking\Http\Resources\TimesheetResource;
use OpenApi\Attributes as OA;

/**
 * A punch entered directly by the personnel office, with a mandatory reason, written to the immutable log as a rectification.
 */
final class ManualEntryController extends Controller
{
    use ApiResponse;
    use InteractsWithAttendance;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/attendance/manual-entry', operationId: 'attendanceManualEntry', summary: 'Enter a missed or wrong punch for an employee (personnel office, reason mandatory, audit logged)', security: self::SECURITY, tags: ['Attendance'], responses: [new OA\Response(response: 201, description: 'Manual punch recorded, with the timesheet of the day'), new OA\Response(response: 422, description: 'Reason missing or the punch does not fit the shift')])]
    public function store(ManualEntryRequest $request, AttendanceDirectory $directory, RecordManualAttendanceEntryHandler $handler): JsonResponse
    {
        $outcome = $handler->handle(new RecordManualAttendanceEntryCommand(
            employeeId: (string) $request->validated('employee_id'),
            eventType: ClockEventType::from((string) $request->validated('event_type')),
            occurredAt: CarbonImmutable::parse((string) $request->validated('occurred_at'))->utc(),
            workMode: WorkMode::tryFrom((string) $request->validated('work_mode', WorkMode::OnSiteOffice->value)) ?? WorkMode::OnSiteOffice,
            reason: (string) $request->validated('reason'),
            recordedByUserId: $this->userId(),
            actorEmployeeId: $directory->employeeIdOfUserOrNull($request->user()),
            ipAddress: $request->ip(),
            userAgent: $request->userAgent(),
        ));

        return $this->createdResponse([
            'event' => new ClockEventResource($outcome->event),
            'timesheet' => $outcome->timesheet === null ? null : new TimesheetResource($outcome->timesheet),
        ], $this->message('manual_entry_recorded'));
    }
}
